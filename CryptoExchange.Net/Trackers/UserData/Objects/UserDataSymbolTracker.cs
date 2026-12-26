using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoExchange.Net.Trackers.UserData.Objects
{
    /// <summary>
    /// Tracker for symbols used in UserDataTracker
    /// </summary>
    public class UserDataSymbolTracker
    {
        private readonly ILogger _logger;
        private readonly List<SharedSymbol> _trackedSymbols;
        private readonly bool _onlyTrackProvidedSymbols;
        private readonly object _symbolLock = new object();
        private readonly Func<CancellationToken, Task<SharedSpotSymbol[]?>>? _requestSymbols;
        private readonly object _requestSymbolsLock = new object();
        private readonly TimeSpan _maxRequestWaitTime = TimeSpan.FromSeconds(5);
        private readonly Dictionary<string, int> _unlistedSymbols = new Dictionary<string, int>();
        private Dictionary<string, SharedSymbol> _requestedSymbols = new Dictionary<string, SharedSymbol>();
        private DateTime? _lastSymbolsRequest;
        private Task _symbolsRequest = Task.CompletedTask;

        /// <summary>
        /// ctor
        /// </summary>
        public UserDataSymbolTracker(ILogger logger, UserDataTrackerConfig config) : this(logger, config, null)
        {
        }

        /// <summary>
        /// ctor
        /// </summary>
        public UserDataSymbolTracker(ILogger logger, UserDataTrackerConfig config, Func<CancellationToken, Task<SharedSpotSymbol[]?>>? requestSymbols)
        {
            _logger = logger;
            _trackedSymbols = config.TrackedSymbols?.ToList() ?? [];
            _onlyTrackProvidedSymbols = config.OnlyTrackProvidedSymbols;
            _requestSymbols = requestSymbols;
        }

        /// <summary>
        /// Get the SharedSymbol for a symbol name which wasn't known when the update was parsed, for example a symbol listed after the tracker started.
        /// The symbols are requested again at most once per minute, and less often for a name that still isn't listed.
        /// </summary>
        internal async Task<SharedSymbol?> GetSymbolAsync(string? symbolName, CancellationToken ct)
        {
            if (_requestSymbols == null || symbolName == null)
                return null;

            TimeSpan waitTime;
            lock (_requestSymbolsLock)
            {
                if (_requestedSymbols.TryGetValue(symbolName, out var symbol))
                    return symbol;

                // Some names are never listed, so each request without the name doubles the time until the next one
                if (!_unlistedSymbols.TryGetValue(symbolName, out var requestCount))
                    _unlistedSymbols[symbolName] = 0;

                if (_symbolsRequest.IsCompleted)
                {
                    var requestInterval = TimeSpan.FromMinutes(Math.Min(Math.Pow(2, requestCount), 10));
                    if (_lastSymbolsRequest != null && DateTime.UtcNow - _lastSymbolsRequest < requestInterval)
                        return null;

                    _lastSymbolsRequest = DateTime.UtcNow;
                    _logger.LogDebug("Requesting symbols to resolve unknown symbol {Symbol}", symbolName);
                    _symbolsRequest = Task.Run(() => UpdateRequestedSymbolsAsync(ct));
                }

                waitTime = _lastSymbolsRequest!.Value + _maxRequestWaitTime - DateTime.UtcNow;
            }

            // The request can be waiting for a rate limit, which shouldn't hold up the updates of other symbols
            if (waitTime > TimeSpan.Zero)
                await Task.WhenAny(_symbolsRequest, Task.Delay(waitTime, ct)).ConfigureAwait(false);

            lock (_requestSymbolsLock)
                return _requestedSymbols.TryGetValue(symbolName, out var symbol) ? symbol : null;
        }

        private async Task UpdateRequestedSymbolsAsync(CancellationToken ct)
        {
            SharedSpotSymbol[]? symbols;
            try
            {
                symbols = await _requestSymbols!(ct).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                if (!ct.IsCancellationRequested)
                    _logger.LogWarning(ex, "Requesting symbols failed");
                return;
            }

            if (symbols == null)
                return;

            var requestedSymbols = new Dictionary<string, SharedSymbol>();
            foreach (var item in symbols)
            {
                // Same as ExchangeSymbolCache, which doesn't change the casing of the assets
                requestedSymbols[item.Name] = new SharedSymbol(item.TradingMode, item.BaseAsset, item.QuoteAsset, item.Name)
                {
                    DeliverTime = (item as SharedFuturesSymbol)?.DeliveryTime
                };
            }

            lock (_requestSymbolsLock)
            {
                _requestedSymbols = requestedSymbols;
                foreach (var name in _unlistedSymbols.Keys.ToList())
                {
                    if (requestedSymbols.ContainsKey(name))
                        _unlistedSymbols.Remove(name);
                    else
                        _unlistedSymbols[name]++;
                }
            }
        }

        /// <summary>
        /// Get currently tracked symbols
        /// </summary>
        /// <returns></returns>
        public IEnumerable<SharedSymbol> GetTrackedSymbols()
        {
            lock (_symbolLock)            
                return _trackedSymbols.ToList();            
        }

        /// <summary>
        /// Check whether a symbol is in the tracked symbols list and should be processed
        /// </summary>
        public bool ShouldProcess(SharedSymbol symbol)
        {
            if (!_onlyTrackProvidedSymbols)
                return true;

            return _trackedSymbols.Any(y => y.TradingMode == symbol!.TradingMode && y.BaseAsset == symbol.BaseAsset && y.QuoteAsset == symbol.QuoteAsset);
        }

        /// <summary>
        /// Update the tracked symbol list with potential new symbols
        /// </summary>
        public void UpdateTrackedSymbols(IEnumerable<SharedSymbol> symbols, bool addByUser = false)
        {
            if (!addByUser && _onlyTrackProvidedSymbols)
                return;

            lock (_symbolLock)
            {
                foreach (var symbol in symbols.Distinct())
                {
                    if (!_trackedSymbols.Any(x => x.TradingMode == symbol.TradingMode && x.BaseAsset == symbol.BaseAsset && x.QuoteAsset == symbol.QuoteAsset))
                    {
                        _trackedSymbols.Add(symbol);
                        _logger.LogDebug("Adding {TradingMode}.{BaseAsset}/{QuoteAsset} to symbol tracking list", symbol.TradingMode, symbol.BaseAsset, symbol.QuoteAsset);
                    }
                }
            }
        }

        /// <summary>
        /// Remove a symbol from the list
        /// </summary>
        public void RemoveTrackedSymbol(SharedSymbol symbol)
        {
            lock (_symbolLock)
            {
                var symbolToRemove = _trackedSymbols.SingleOrDefault(x => x.TradingMode == symbol.TradingMode && x.BaseAsset == symbol.BaseAsset && x.QuoteAsset == symbol.QuoteAsset);
                if (symbolToRemove != null)
                    _trackedSymbols.Remove(symbolToRemove);
            }
        }
    }
}
