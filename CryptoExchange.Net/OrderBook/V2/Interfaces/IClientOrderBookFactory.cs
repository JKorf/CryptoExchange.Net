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
        /// Whether an client order book can be create for the trading mode and depth
        /// </summary>
        bool IsSupported(TradingMode mode, int depth);

        /// <summary>
        /// Get the different supported depths for an order book
        /// </summary>
        ClientOrderBookDepthSupport? GetDepthSupport(TradingMode mode);

        /// <summary>
        /// Get the underlying book data stream type for the trading mode. Returns null if the trading mode is not supported
        /// </summary>
        BookDataType? GetBookDataType(TradingMode mode);

        /// <summary>
        /// Whether a full depth order book is supported
        /// </summary>
        bool SupportsFull(TradingMode mode);
        
        /// <summary>
        /// Determine the lowest depth available for the book, bigger than the minimal level.
        /// </summary>
        bool GetBestSupportedLevel(TradingMode mode, int minimalLevel, bool allowSmaller, out int? bestSupportedLevel);

        /// <summary>
        /// Create a new order book
        /// </summary>
        IClientOrderBook Create(SharedSymbol symbol, int? levels = null, ExchangeParameters? exchangeParameters = null);
    }
}