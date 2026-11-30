using CryptoExchange.Net.Objects;
using System;
using System.Linq;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Options for subscribing to leverage updates
    /// </summary>
    public class SubscribeLeverageOptions : CapabilityOptions<SubscribeLeverageRequest, ISubscribeLeverageSocket>
    {
        /// <inheritdoc />
        public override string Description => "Subscribe to futures leverage updates";

        private static readonly RequestParameterDescription[] _defaultParameterRules = new[]
        {
            RequestParameterRule<SubscribeLeverageRequest>.Optional(x => x.TradingMode, "Filter leverage updates by trading mode", TradingMode.PerpetualLinear),
        };

        /// <summary>
        /// ctor
        /// </summary>
        public SubscribeLeverageOptions(string exchange, bool needsAuthentication) : base(exchange, needsAuthentication, nameof(ISubscribeLeverageSocket.SubscribeToLeverageUpdatesAsync), _defaultParameterRules, SharedTradingModeSets.Futures)
        {
        }
    }
}
