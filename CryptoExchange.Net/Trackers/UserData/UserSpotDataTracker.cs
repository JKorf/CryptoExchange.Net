using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Trackers.UserData.Interfaces;
using CryptoExchange.Net.Trackers.UserData.ItemTrackers;
using CryptoExchange.Net.Trackers.UserData.Objects;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoExchange.Net.Trackers.UserData
{
    /// <summary>
    /// Spot user data tracker
    /// </summary>
    public class UserSpotDataTracker : UserDataTracker, IUserSpotDataTracker
    {
        private readonly IGetSpotSymbolsRest _symbolClient;
        private readonly ExchangeParameters? _exchangeParameters;

        /// <inheritdoc />
        protected override UserDataItemTracker[] DataTrackers { get; } 
        /// <inheritdoc />
        public IUserDataTracker<SharedBalance> Balances { get; }
        /// <inheritdoc />
        public IUserDataTracker<SharedSpotOrder> Orders { get; }
        /// <inheritdoc />
        public IUserDataTracker<SharedUserTrade>? Trades { get; }

        /// <summary>
        /// ctor
        /// </summary>
        public UserSpotDataTracker(
            ILogger logger,
            IGetSpotSymbolsRest symbolRestClient,

            IGetBalancesRest balanceRestClient,
            ISubscribeBalancesSocket? balanceSocketClient,

            IGetOpenSpotOrdersRest openOrderRestClient,
            IGetClosedSpotOrdersRest closedOrderRestClient,
            ISubscribeSpotOrdersSocket? subscribeSpotOrdersOperation,

            IGetSpotUserTradeHistoryRest? getSpotUserTradeHistoryRestClient,
            ISubscribeUserTradesSocket? userTradeSocketClient,

            string? userIdentifier,
            SpotUserDataTrackerConfig config,
            ExchangeParameters? exchangeParameters = null) : base(logger, symbolRestClient.Exchange, config, userIdentifier)
        {
            // create trackers
            _symbolClient = symbolRestClient;
            _exchangeParameters = exchangeParameters;

            var trackers = new List<UserDataItemTracker>();

            var balanceTracker = new BalanceTracker(logger, SymbolTracker, balanceRestClient, balanceSocketClient, SharedAccountType.Spot, config.BalancesConfig, exchangeParameters);
            Balances = balanceTracker;
            trackers.Add(balanceTracker);

            var orderTracker = new SpotOrderTracker(logger, SymbolTracker, openOrderRestClient, closedOrderRestClient, subscribeSpotOrdersOperation, config.OrdersConfig, config.TrackedSymbols, config.OnlyTrackProvidedSymbols, exchangeParameters);
            Orders = orderTracker;
            trackers.Add(orderTracker);

            if (config.TrackTrades)
            {
                if (getSpotUserTradeHistoryRestClient == null)
                    throw new ArgumentException("Trade tracking is enabled, but no user trade API client is available");

                var tradeTracker = new SpotUserTradeTracker(logger, SymbolTracker, getSpotUserTradeHistoryRestClient, userTradeSocketClient, config.UserTradesConfig, config.TrackedSymbols, config.OnlyTrackProvidedSymbols, exchangeParameters);
                Trades = tradeTracker;
                trackers.Add(tradeTracker);

                orderTracker.OnTradeUpdate += tradeTracker.HandleUpdateAsync;
                tradeTracker.GetTrackedOrderIds = () => orderTracker.Values.Select(x => x.OrderId).ToArray();
            }

            DataTrackers = trackers.ToArray();
        }

        /// <inheritdoc />
        protected override async Task<CallResult> DoStartAsync(CancellationToken ct = default)
        {
            var symbolResult = await _symbolClient.GetSpotSymbolsAsync(new GetSymbolsRequest(exchangeParameters: _exchangeParameters), ct).ConfigureAwait(false);
            if (!symbolResult.Success)
            {
                _logger.LogWarning("Failed to start UserSpotDataTracker; symbols request failed: {Error}", symbolResult.Error);
                return CallResult.Fail(symbolResult.Error);
            }

            return CallResult.Ok();
        }

        /// <inheritdoc />
        protected override async Task<SharedSpotSymbol[]?> RequestSymbolsAsync(CancellationToken ct)
        {
            var symbolResult = await _symbolClient.GetSpotSymbolsAsync(new GetSymbolsRequest(exchangeParameters: _exchangeParameters), ct).ConfigureAwait(false);
            if (!symbolResult.Success)
            {
                if (!ct.IsCancellationRequested)
                    _logger.LogWarning("UserSpotDataTracker symbols request failed: {Error}", symbolResult.Error);
                return null;
            }

            return symbolResult.Data;
        }

        /// <summary>
        /// Add symbols to the list of symbols for which data is being tracked
        /// </summary>
        /// <param name="symbols">Symbols to add</param>
        public void AddTrackedSymbolsAsync(IEnumerable<SharedSymbol> symbols)
        {
            if (symbols.Any(x => x.TradingMode != TradingMode.Spot))
                throw new ArgumentException("Futures symbol not allowed in spot tracker", nameof(symbols));

            SymbolTracker.UpdateTrackedSymbols(symbols, true);
        }

        /// <summary>
        /// Remove a symbol from the list of symbols for which data is being tracked. Also removes stored data for that symbol.
        /// Note that the symbol will be added again if new data for that symbol is received, unless the OnlyTrackProvidedSymbols option has been set to true.
        /// </summary>
        /// <param name="symbol">Symbol to remove</param>
        public void RemoveTrackedSymbolAsync(SharedSymbol symbol)
        {
            SymbolTracker.RemoveTrackedSymbol(symbol);

            ((SpotOrderTracker)Orders).ClearDataForSymbol(symbol);
            ((SpotUserTradeTracker?)Trades)?.ClearDataForSymbol(symbol);
        }
    }
}
