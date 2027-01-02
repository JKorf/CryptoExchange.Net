namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Request to subscribe to futures trigger order updates
    /// </summary>
    public record SubscribeFuturesTriggerOrderRequest : SharedRequest
    {
        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="tradingMode">Trading mode</param>
        /// <param name="exchangeParameters">Exchange specific parameters</param>
        public SubscribeFuturesTriggerOrderRequest(TradingMode? tradingMode = null, ExchangeParameters? exchangeParameters = null)
            : base(tradingMode, exchangeParameters)
        {
        }
    }
}
