using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Trackers.UserData.Objects;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoExchange.Net.Trackers.UserData.ItemTrackers
{
    /// <summary>
    /// Futures user trade tracker
    /// </summary>
    public class FuturesUserTradeTracker : UserDataItemTracker<SharedUserTrade>
    {
        private readonly IGetFuturesUserTradeHistoryRest _restClient;
        private readonly ISubscribeUserTradesSocket? _socketClient;
        private readonly ExchangeParameters? _exchangeParameters;
        private readonly TimeSpan _pollOverlapPeriod = TimeSpan.FromSeconds(3);
        private ConcurrentDictionary<SharedSymbol, (DateTime StartTime, DateTime EndTime)> _missedPeriods = new();

        internal Func<string[]>? GetTrackedOrderIds { get; set; }

        /// <summary>
        /// ctor
        /// </summary>
        public FuturesUserTradeTracker(
            ILogger logger,
            UserDataSymbolTracker symbolTracker,
            IGetFuturesUserTradeHistoryRest restClient,
            ISubscribeUserTradesSocket? socketClient,
            TrackerItemConfig config,
            IEnumerable<SharedSymbol> symbols,
            bool onlyTrackProvidedSymbols,
            ExchangeParameters? exchangeParameters = null
            ) : base(logger, symbolTracker, UserDataType.Trades, restClient.Exchange)
        {
            if (socketClient == null)
                config = config with { PollIntervalConnected = config.PollIntervalDisconnected };
            SetConfig(config);

            _restClient = restClient;
            _socketClient = socketClient;
            _exchangeParameters = exchangeParameters;
        }

        internal void ClearDataForSymbol(SharedSymbol symbol)
        {
            // Old trades would otherwise be raised again when the symbol is added back
            foreach (var period in _missedPeriods)
            {
                if (period.Key.TradingMode == symbol.TradingMode
                    && period.Key.BaseAsset == symbol.BaseAsset
                    && period.Key.QuoteAsset == symbol.QuoteAsset
                    && period.Key.DeliverTime == symbol.DeliverTime)
                {
                    _missedPeriods.TryRemove(period.Key, out _);
                }
            }

            foreach (var order in _store)
            {
                if (order.Value.SharedSymbol!.TradingMode == symbol.TradingMode
                    && order.Value.SharedSymbol.BaseAsset == symbol.BaseAsset
                    && order.Value.SharedSymbol.QuoteAsset == symbol.QuoteAsset
                    && order.Value.SharedSymbol.DeliverTime == symbol.DeliverTime)
                {
                    _store.TryRemove(order.Key, out _);
                }
            }
        }

        /// <inheritdoc />
        protected override string GetKey(SharedUserTrade item) =>
            item.SharedSymbol == null ? item.Id : item.SharedSymbol.BaseAsset + item.SharedSymbol.QuoteAsset + item.Id;
        /// <inheritdoc />
        protected override bool? CheckIfUpdateShouldBeApplied(SharedUserTrade existingItem, SharedUserTrade updateItem) => false;
        /// <inheritdoc />
        protected override bool Update(SharedUserTrade existingItem, SharedUserTrade updateItem) => false; // trades are never updated
        /// <inheritdoc />
        protected override TimeSpan GetAge(DateTime time, SharedUserTrade item) => time - item.Timestamp;

        /// <inheritdoc />
        protected override async Task<bool> DoPollAsync()
        {
            var anyError = false;
            var missedPeriods = new ConcurrentDictionary<SharedSymbol, (DateTime StartTime, DateTime EndTime)>();
            var fromTimeTrades = GetTradesRequestStartTime();
            var updatedPollTime = DateTime.UtcNow;
            foreach (var symbol in _symbolTracker.GetTrackedSymbols())
            {
                var hasMissedPeriod = _missedPeriods.TryGetValue(symbol, out var missedPeriod) && CanStillRequest(missedPeriod.StartTime);
                var error = await RequestTradesAsync(symbol, fromTimeTrades, null).ConfigureAwait(false);
                if (error != null)
                {
                    anyError = true;

                    _initialPollingError ??= error;
                    if (!_firstPollDone)
                        break;

                    // The last poll time moves on when another symbol succeeds, so remember what to request again
                    var missedStartTime = hasMissedPeriod ? missedPeriod.StartTime : fromTimeTrades;
                    // Some exchanges reject a request for more than 7 days
                    var missedEndTime = updatedPollTime - missedStartTime > TimeSpan.FromDays(7) ? missedStartTime.AddDays(7) : updatedPollTime;
                    missedPeriods[symbol] = (missedStartTime, missedEndTime);
                    continue;
                }

                _lastDataTimeBeforeDisconnect = null;
                _lastPollTime = updatedPollTime;

                if (hasMissedPeriod && missedPeriod.StartTime < fromTimeTrades)
                {
                    error = await RequestTradesAsync(symbol, missedPeriod.StartTime, missedPeriod.EndTime).ConfigureAwait(false);
                    if (error != null)
                    {
                        anyError = true;
                        missedPeriods[symbol] = missedPeriod;
                    }
                }
            }

            _missedPeriods = missedPeriods;
            if (!anyError)
            {
                _lastDataTimeBeforeDisconnect = null;
                _lastPollTime = updatedPollTime;
            }

            return anyError;
        }

        private async Task<Error?> RequestTradesAsync(SharedSymbol symbol, DateTime startTime, DateTime? endTime)
        {
            var tradesResult = await _restClient.GetFuturesUserTradeHistoryAsync(new GetUserTradesRequest(symbol, startTime: startTime, endTime: endTime, exchangeParameters: _exchangeParameters)).ConfigureAwait(false);
            if (!tradesResult.Success)
                return tradesResult.Error;

            // Filter trades to only include where timestamp is after the start time OR it's part of an order we're tracking
            var relevantTrades = tradesResult.Data.Where(x => x.Timestamp >= _startTime || (GetTrackedOrderIds?.Invoke() ?? []).Any(o => o == x.OrderId)).ToArray();
            if (relevantTrades.Length > 0)
                await HandleUpdateAsync(UpdateSource.Poll, tradesResult.Data).ConfigureAwait(false);

            return null;
        }

        private bool CanStillRequest(DateTime startTime)
        {
            // Trades older than the retention time were removed and would be raised as new again
            // Add a minute since the trades get older while they're requested
            var age = DateTime.UtcNow - startTime + TimeSpan.FromMinutes(1);
            var maxAge = _restClient.GetFuturesUserTradeHistoryOptions.MaxAge;
            return age < _retentionTime && (maxAge == null || age < maxAge);
        }

        private DateTime GetTradesRequestStartTime()
        {
            // Determine the timestamp from which we need to request trades from
            // Use the timestamp we last know the correct state of the data
            DateTime? fromTime = null;
            string? source = null;

            // Use the last timestamp we we received data from the websocket as state should be correct at that time.
            if (_lastDataTimeBeforeDisconnect.HasValue && (fromTime == null || fromTime > _lastDataTimeBeforeDisconnect.Value))
            {
                fromTime = _lastDataTimeBeforeDisconnect.Value.Add(-_pollOverlapPeriod);
                source = "LastDataTimeBeforeDisconnect";
            }

            // If we've previously polled use that timestamp to request data from
            if (_lastPollTime.HasValue && (fromTime == null || _lastPollTime.Value > fromTime))
            {
                fromTime = _lastPollTime.Value.Add(-_pollOverlapPeriod);
                source = "LastPollTime";
            }

            if (fromTime == null)
            {
                fromTime = _startTime;
                source = "StartTime";
            }

            var now = DateTime.UtcNow;
            if (now - fromTime < TimeSpan.FromSeconds(5))
            {
                // Set it to at least 5 seconds in the past to prevent issues when local time isn't in sync
                fromTime = DateTime.UtcNow.AddSeconds(-5);
            }

            _logger.LogTrace("{DataType} UserDataTracker poll startTime filter based on {Source}: {Time:yyyy-MM-dd HH:mm:ss.fff}", DataType, source, fromTime);
            return fromTime!.Value;
        }

        /// <inheritdoc />
        protected override Task<WebSocketResult<UpdateSubscription?>> DoSubscribeAsync(CancellationToken ct)
        {
            if (_socketClient == null)
                return Task.FromResult(new WebSocketResult<UpdateSubscription?>(_exchange!, default!, default));

            if (ct.IsCancellationRequested)
                return Task.FromResult(WebSocketResult.Fail<UpdateSubscription?>(_socketClient.Exchange, new CancellationRequestedError()));

            return ExchangeHelpers.ProcessQueuedAsync<SharedUserTrade[]>(
                async handler => await _socketClient.SubscribeToUserTradeUpdatesAsync(new SubscribeUserTradeRequest(exchangeParameters: _exchangeParameters), handler, ct: ct).ConfigureAwait(false),
                x => HandleUpdateAsync(UpdateSource.Push, x.Data))!;
        }

    }
}
