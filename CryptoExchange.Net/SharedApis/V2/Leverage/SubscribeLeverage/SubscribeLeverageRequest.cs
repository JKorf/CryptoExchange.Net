namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Request to subscribe to leverage updates
    /// </summary>
    public record SubscribeLeverageRequest : SharedRequest
    {
        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="tradingMode">Trading mode</param>
        /// <param name="exchangeParameters">Exchange specific parameters</param>
        public SubscribeLeverageRequest(TradingMode? tradingMode = null, ExchangeParameters? exchangeParameters = null)
            : base(tradingMode, exchangeParameters)
        {
        }
    }
}
