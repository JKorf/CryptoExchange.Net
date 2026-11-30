using CryptoExchange.Net.Objects;
using System;
using System.Linq;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Options for subscribing to trigger order updates
    /// </summary>
    public class SubscribeFuturesTriggerOrderOptions : CapabilityOptions<SubscribeFuturesTriggerOrderRequest, ISubscribeFuturesTriggerOrdersSocket>
    {
        /// <inheritdoc />
        public override string Description => "Subscribe to futures trigger order updates";

        private static readonly RequestParameterDescription[] _defaultParameterRules = new[]
        {
            RequestParameterRule<SubscribeFuturesTriggerOrderRequest>.Optional(x => x.TradingMode, "Filter futures trigger order updates by trading mode", TradingMode.PerpetualLinear),
        };

        /// <summary>
        /// ctor
        /// </summary>
        public SubscribeFuturesTriggerOrderOptions(string exchange, bool needsAuthentication) : base(exchange, needsAuthentication, nameof(ISubscribeFuturesTriggerOrdersSocket.SubscribeToFuturesTriggerOrderUpdatesAsync), _defaultParameterRules, SharedTradingModeSets.Futures)
        {
        }
    }
}
