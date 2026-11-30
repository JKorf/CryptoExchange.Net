using CryptoExchange.Net.SharedApis;

namespace CryptoExchange.Net.OrderBook.V2.Interfaces
{
    /// <summary>
    /// Order book factory
    /// </summary>
    public interface IClientOrderBookFactory
    {
        /// <summary>
        /// Exchange the book factory is for
        /// </summary>
        string Exchange { get; }

        /// <summary>
        /// Whether an client order book can be create for the trading mode
        /// </summary>
        bool IsSupported(TradingMode mode);

        /// <summary>
        /// Create a new order book
        /// </summary>
        IClientOrderBook Create(SharedSymbol symbol, ExchangeParameters? exchangeParameters = null);
    }
}