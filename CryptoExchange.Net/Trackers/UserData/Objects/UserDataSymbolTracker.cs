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
        private readonly SemaphoreSlim _requestSemaphore = new SemaphoreSlim(1, 1);
        private readonly Dictionary<string, SharedSymbol> _requestedSymbols = new Dictionary<string, SharedSymbol>();
        private readonly HashSet<string> _notListedSymbols = new HashSet<string>();
        private DateTime _lastSymbolsRequest;

        internal Func<CancellationToken, Task<SharedSpotSymbol[]?>>? RequestSymbols { get; set; }

        /// <summary>
        /// ctor
        /// </summary>
        public UserDataSymbolTracker(ILogger logger, UserDataTrackerConfig config)
        {
            _logger = logger;
            _trackedSymbols = config.TrackedSymbols?.ToList() ?? [];
            _onlyTrackProvidedSymbols = config.OnlyTrackProvidedSymbols;
        }

        /// <summary>
        /// Get the SharedSymbol for a symbol name which wasn't in the symbol list when the tracker started
        /// </summary>
        internal async Task<SharedSymbol?> GetSymbolAsync(string? symbolName)
        {
            if (symbolName == null || RequestSymbols == null)
                return null;

            await _requestSemaphore.WaitAsync().ConfigureAwait(false);
            try
            {
                if (_requestedSymbols.TryGetValue(symbolName, out var symbol))
                    return symbol;

                // Some names are never in the symbol list, so request it less often for those
                var requestInterval = TimeSpan.FromMinutes(_notListedSymbols.Contains(symbolName) ? 10 : 1);
                if (DateTime.UtcNow - _lastSymbolsRequest < requestInterval)
                    return null;

                _lastSymbolsRequest = DateTime.UtcNow;

                // Updates for other symbols are waiting for this, so don't wait for a rate limit
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                var symbols = await RequestSymbols(cts.Token).ConfigureAwait(false);
                if (symbols == null)
                    return null;

                foreach (var item in symbols)
                {
                    _requestedSymbols[item.Name] = new SharedSymbol(item.TradingMode, item.BaseAsset, item.QuoteAsset, item.Name)
                    {
                        DeliverTime = (item as SharedFuturesSymbol)?.DeliveryTime
                    };
                }

                if (_requestedSymbols.TryGetValue(symbolName, out symbol))
                    return symbol;

                _notListedSymbols.Add(symbolName);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to request symbols for {Symbol}", symbolName);
                return null;
            }
            finally
            {
                _requestSemaphore.Release();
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
