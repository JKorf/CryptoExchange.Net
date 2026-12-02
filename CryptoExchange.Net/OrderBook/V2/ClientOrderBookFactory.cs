using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoExchange.Net.OrderBook.V2
{
    /// <summary>
    /// Client order book factory
    /// </summary>
    public abstract class ClientOrderBookFactory
    {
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
        /// Whether an client order book can be create for the trading mode
        /// </summary>
        public virtual bool IsSupported(TradingMode mode)
        {
            var incrementalApi = _api.GetCapability<ISubscribeIncrementalOrderBookSocket>(mode)?.Capability;
            if (incrementalApi != null && incrementalApi.SubscribeIncrementalOrderBookOptions.UpdateType == SharedOrderBookSubscriptionType.SnapshotThenIncremental)
                // Single subscription pushing snapshot and then incremental updates
                return true;

            var restApi = _api.GetCapability<IGetOrderBook>(mode)?.Capability;
            if (incrementalApi != null && restApi != null)
                // Subscription pushing incremental updates and a REST endpoint to get the snapshot
                return true;
            
            var snapShotApi = _api.GetCapability<ISubscribeOrderBookSocket>(mode)?.Capability;
            if (snapShotApi != null)
                // Subscription pushing full snapshots
                return true;

            return false;
        }

        /// <summary>
        /// Create a new order book
        /// </summary>
        protected virtual IClientOrderBook Create(SharedSymbol symbol, BookConfig config, ExchangeParameters? exchangeParameters = null)
        {
            return new ClientOrderBook(
                _logger,
                symbol,
                config,
                _api.GetCapability<ISubscribeOrderBookSocket>(symbol.TradingMode)?.Capability,
                _api.GetCapability<ISubscribeIncrementalOrderBookSocket>(symbol.TradingMode)?.Capability,
                _api.GetCapability<IGetOrderBookRest>(symbol.TradingMode)?.Capability,
                exchangeParameters);
        }
    }
}
