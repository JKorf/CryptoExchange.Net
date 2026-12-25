using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CryptoExchange.Net.OrderBook.V2
{
    /// <summary>
    /// Client order book type
    /// </summary>
    public enum BookDataType
    {
        /// <summary>
        /// An incremental stream with a snapshot being send initially on the same stream
        /// </summary>
        IncrementalStreamWithSnapshot,
        /// <summary>
        /// An incremental stream with a snapshot being requested with a separate request
        /// </summary>
        IncrementalStreamSeparateSnapshot,
        /// <summary>
        /// A snapshot stream pushing full data every update
        /// </summary>
        SnapshotStream,
    };

    /// <summary>
    /// Client order book factory
    /// </summary>
    public abstract class ClientOrderBookFactory : IClientOrderBookFactory
    {
        /// <summary>
        /// Resolved APIs
        /// </summary>
        protected class ResolvedApis
        {
            /// <summary>
            /// Stream incremental API
            /// </summary>
            public ISubscribeIncrementalOrderBookSocket? IncrementalStreamApi { get; set; }
            /// <summary>
            /// Stream snapshot API
            /// </summary>
            public ISubscribeOrderBookSocket? SnapshotStreamApi { get; set; }
            /// <summary>
            /// Snapshot request API
            /// </summary>
            public IGetOrderBook? SnapshotRequestApi { get; set; }
            /// <summary>
            /// Depth support
            /// </summary>
            public ClientOrderBookDepthSupport? DepthSupport { get; set; } = default!;

            /// <summary>
            /// Type of underlying data stream
            /// </summary>
            public BookDataType BookDataType
            {
                get
                {
                    if (IncrementalStreamApi != null && IncrementalStreamApi.SubscribeIncrementalOrderBookOptions.UpdateType == SharedOrderBookSubscriptionType.SnapshotThenIncremental)
                        return BookDataType.IncrementalStreamWithSnapshot;

                    if (IncrementalStreamApi != null && SnapshotRequestApi != null)
                        return BookDataType.IncrementalStreamSeparateSnapshot;

                    return BookDataType.SnapshotStream;
                }
            }
        }

        /// <summary>
        /// Resolved API cache
        /// </summary>
        protected Dictionary<TradingMode, ResolvedApis> _resolvedApis = new Dictionary<TradingMode, ResolvedApis>();

        /// <summary>
        /// Resolve apis lock
        /// </summary>
        protected readonly object _resolveLock = new object();

        /// <summary>
        /// Logger
        /// </summary>
        protected readonly ILoggerFactory _logger;
        /// <summary>
        /// Api client
        /// </summary>
        protected readonly ISharedApiClientBase _api;

        /// <summary>
        /// Exchange name
        /// </summary>
        public virtual string Exchange => _api.Exchange;

        /// <summary>
        /// ctor
        /// </summary>
        public ClientOrderBookFactory(ILoggerFactory logger, ISharedApiClientBase api)
        {
            _logger = logger;
            _api = api;
        }

        /// <summary>
        /// Overridable setting for forcing snapshot subscription over incremental subscription
        /// </summary>
        protected virtual bool ForceSnapshotSubscription(TradingMode mode) => false;

        /// <summary>
        /// Ensure APIs for the trading mode are resolved
        /// </summary>
        protected ResolvedApis? GetApis(TradingMode mode)
        {
            lock (_resolveLock)
            {
                if (_resolvedApis.TryGetValue(mode, out var apis))
                    return apis;

                apis = ResolveApis(mode);
                if (apis == null)
                    return null;

                _resolvedApis.Add(mode, apis);
                return apis;
            }
        }

        /// <summary>
        /// Resolve order book APIs for the trading mode
        /// </summary>
        protected virtual ResolvedApis? ResolveApis(TradingMode mode)
        {
            var apis = new ResolvedApis
            {
                IncrementalStreamApi = ForceSnapshotSubscription(mode) ? null : _api.GetCapability<ISubscribeIncrementalOrderBookSocket>(mode)?.Capability,
                SnapshotStreamApi = _api.GetCapability<ISubscribeOrderBookSocket>(mode)?.Capability,
                SnapshotRequestApi = ForceSnapshotSubscription(mode) ? null : _api.GetCapability<IGetOrderBook>(mode)?.Capability,
            };

            if (apis.IncrementalStreamApi == null && apis.SnapshotStreamApi == null)
                // No stream API available
                return null;

            if (apis.IncrementalStreamApi != null && apis.IncrementalStreamApi.SubscribeIncrementalOrderBookOptions.UpdateType == SharedOrderBookSubscriptionType.OnlyIncremental
                && apis.SnapshotStreamApi == null
                && apis.SnapshotRequestApi == null)
                // Stream only supplies changes and no snapshot API available
                return null;

            DetermineDepthSupport(apis);
            return apis;
        }

        /// <summary>
        /// Determine depth support for the APIs
        /// </summary>
        protected virtual void DetermineDepthSupport(ResolvedApis apis)
        {
            if (apis.BookDataType == BookDataType.IncrementalStreamWithSnapshot)
            {
                if (apis.IncrementalStreamApi == null)
                    return;

                apis.DepthSupport = new ClientOrderBookDepthSupport
                {
                    SnapshotDepthSupport = apis.IncrementalStreamApi!.SubscribeIncrementalOrderBookOptions.DepthSupport,
                    StreamDepthSupport = apis.IncrementalStreamApi.SubscribeIncrementalOrderBookOptions.DepthSupport
                };
                return;
            }

            if (apis.BookDataType == BookDataType.IncrementalStreamSeparateSnapshot)
            {
                if (apis.SnapshotRequestApi == null || apis.IncrementalStreamApi == null)
                    return;

                apis.DepthSupport = new ClientOrderBookDepthSupport
                {
                    SnapshotDepthSupport = apis.SnapshotRequestApi!.GetOrderBookOptions.DepthSupport,
                    StreamDepthSupport = apis.IncrementalStreamApi!.SubscribeIncrementalOrderBookOptions.DepthSupport
                };
                return;
            }

            if (apis.BookDataType == BookDataType.SnapshotStream)
            {
                if (apis.SnapshotStreamApi == null)
                    return;

                apis.DepthSupport = new ClientOrderBookDepthSupport
                {
                    SnapshotDepthSupport = apis.SnapshotStreamApi!.SubscribeOrderBookOptions.DepthSupport,
                    StreamDepthSupport = apis.SnapshotStreamApi.SubscribeOrderBookOptions.DepthSupport
                };
                return;
            }
        }

        /// <summary>
        /// Whether an client order book can be created for the trading mode
        /// </summary>
        public virtual bool IsSupported(TradingMode mode)
        {
            var resolvedApis = GetApis(mode);
            if (resolvedApis == null)
                return false;

            if (resolvedApis.DepthSupport == null)
                return false;

            return true;
        }

        /// <summary>
        /// Whether an client order book can be created for the trading mode and depth
        /// </summary>
        public virtual bool IsSupported(TradingMode mode, int snapshotDepth)
        {
            var resolvedApis = GetApis(mode);
            if (resolvedApis == null)
                return false;

            if (resolvedApis.DepthSupport == null)
                return false;

            return resolvedApis.DepthSupport.SnapshotDepthSupport.IsSupported(snapshotDepth)
                && (resolvedApis.DepthSupport.StreamDepthSupport.IsSupported(snapshotDepth) || resolvedApis.DepthSupport.StreamDepthSupport.SupportsFullDepth);
        }

        /// <summary>
        /// Determine the lowest depth available for the book, bigger than the minimal level.
        /// </summary>
        public virtual bool GetBestSupportedLevel(TradingMode mode, int minimalLevel, bool allowSmaller, out int? bestSupportedLevel)
        {
            bestSupportedLevel = null;
            var resolvedApis = GetApis(mode);
            if (resolvedApis == null)
                return false;

            if (resolvedApis.DepthSupport == null)
                return false;

            // Only IncrementalStreamSeparateSnapshot can have different depth rules for snapshot and incremental stream
            if (resolvedApis.BookDataType != BookDataType.IncrementalStreamSeparateSnapshot)
            {
                var bestLevel = resolvedApis.DepthSupport.StreamDepthSupport.GetSupportedDepth(minimalLevel);
                if (bestLevel < minimalLevel && !allowSmaller)
                    return false;

                bestSupportedLevel = bestLevel;
                return true;
            }

            var bestStreamLevel = resolvedApis.DepthSupport.StreamDepthSupport.GetSupportedDepth(minimalLevel);
            var bestSnapshotLevel = resolvedApis.DepthSupport.SnapshotDepthSupport.GetSupportedDepth(minimalLevel);
            if (bestStreamLevel == null)
            {
                if (bestSnapshotLevel < minimalLevel && !allowSmaller)
                    return false;

                bestSupportedLevel = bestSnapshotLevel;
                return true;
            }

            if (bestSnapshotLevel == null)
            {
                if (bestStreamLevel < minimalLevel && !allowSmaller)
                    return false;

                bestSupportedLevel = bestStreamLevel;
                return true;
            }

            if (bestStreamLevel == bestSnapshotLevel)
            {
                if (bestStreamLevel < minimalLevel && !allowSmaller)
                    return false;

                bestSupportedLevel = bestStreamLevel;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Get info on the supported depths for the trading mode. Returns null if the trading mode is not supported
        /// </summary>
        public ClientOrderBookDepthSupport? GetDepthSupport(TradingMode mode)
        {
            var resolvedApis = GetApis(mode);
            if (resolvedApis == null)
                return null;

            return resolvedApis.DepthSupport;
        }

        /// <summary>
        /// Get the underlying book data stream type for the trading mode. Returns null if the trading mode is not supported
        /// </summary>
        public BookDataType? GetBookDataType(TradingMode mode)
        {
            var resolvedApis = GetApis(mode);
            if (resolvedApis == null)
                return null;

            return resolvedApis.BookDataType;
        }

        /// <summary>
        /// Whether a full depth order book is supported
        /// </summary>
        public bool SupportsFull(TradingMode mode)
        {
            var resolvedApis = GetApis(mode);
            if (resolvedApis == null)
                return false;

            if (resolvedApis.DepthSupport == null)
                return false;

            return resolvedApis.DepthSupport.SupportsFullDepth;
        }

        /// <summary>
        /// Create a new order book
        /// </summary>
        protected virtual IClientOrderBook Create(SharedSymbol symbol, BookConfig config, ExchangeParameters? exchangeParameters = null)
        {
            if (config.StrictLevels && config.SnapshotDepth == null)
                throw new NotSupportedException($"Invalid configuration; StrictLevels is enabled but SnapshotDepth is not set");

            var resolvedApis = GetApis(symbol.TradingMode);
            if (resolvedApis == null)
                throw new NotSupportedException($"Trading mode {symbol.TradingMode} is not supported");

            if (resolvedApis.DepthSupport == null)
                throw new NotSupportedException($"Trading mode {symbol.TradingMode} failed to determine depth support");

            if (config.SnapshotDepth != null && !resolvedApis.DepthSupport.SnapshotDepthSupport.IsSupported(config.SnapshotDepth))
                throw new NotSupportedException($"Snapshot depth {config.SnapshotDepth} is not supported for trading mode {symbol.TradingMode}");

            if (config.IncrementalDepth != null && !resolvedApis.DepthSupport.StreamDepthSupport.IsSupported(config.IncrementalDepth))
                throw new NotSupportedException($"Incremental depth {config.IncrementalDepth} is not supported for trading mode {symbol.TradingMode}");

            return new ClientOrderBook(
                _logger,
                symbol,
                config,
                resolvedApis.BookDataType,
                resolvedApis.SnapshotStreamApi,
                resolvedApis.IncrementalStreamApi,
                resolvedApis.SnapshotRequestApi,
                exchangeParameters);
        }

        /// <inheritdoc />
        public abstract IClientOrderBook Create(SharedSymbol symbol, int? levels = null, ExchangeParameters? exchangeParameters = null);
    }

    /// <summary>
    /// Client order book depth support
    /// </summary>
    public record ClientOrderBookDepthSupport
    {
        /// <summary>
        /// Update stream depth support
        /// </summary>
        public SharedDepthSupport StreamDepthSupport { get; init; } = default!;
        /// <summary>
        /// Snapshot stream depth support
        /// </summary>
        public SharedDepthSupport SnapshotDepthSupport { get; init; } = default!;

        /// <summary>
        /// Whether full depth is supported. Note that bigger than 500 depth is considered full.
        /// </summary>
        public bool SupportsFullDepth
        {
            get
            {
                if (!StreamDepthSupport.SupportsFullDepth)
                    return false;

                var snapshotMaxDepth = SnapshotDepthSupport.GetSupportedDepth(int.MaxValue);
                return snapshotMaxDepth == null || snapshotMaxDepth >= 500;
            }
        }
    }
}
