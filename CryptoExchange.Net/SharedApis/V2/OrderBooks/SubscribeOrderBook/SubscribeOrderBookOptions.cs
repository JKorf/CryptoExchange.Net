using CryptoExchange.Net.Objects;
using System;
using System.Linq;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Options for subscribing to order book snapshot updates
    /// </summary>
    public class SubscribeOrderBookOptions : CapabilityOptions<SubscribeOrderBookRequest, ISubscribeOrderBookSocket>
    {
        /// <inheritdoc />
        public override string Description => "Subscribe to order book updates for a symbol";

        private static readonly RequestParameterDescription[] _defaultParameterRules = new[]
        {
            RequestParameterRule<SubscribeOrderBookRequest>.Optional(x => x.Symbol, "The symbol to subscribe to", new SharedSymbol(TradingMode.Spot, "ETH", "USDT")),
            RequestParameterRule<SubscribeOrderBookRequest>.Optional(x => x.Symbols, "The symbols to subscribe to", new[] { new SharedSymbol(TradingMode.Spot, "ETH", "USDT") }),
            RequestParameterRule<SubscribeOrderBookRequest>.Optional(x => x.Limit, "The order book depth", 100),
        };

        /// <summary>
        /// Order book depths supported for updates
        /// </summary>
        public int[] SupportedLimits => DepthSupport.SupportedDepths ?? [];

        /// <summary>
        /// Depth support
        /// </summary>
        public SharedDepthSupport DepthSupport { get; }

        /// <summary>
        /// ctor
        /// </summary>
        public SubscribeOrderBookOptions(string exchange, bool needsAuthentication, int[] limits, bool fullDepthSupported)
            : base(exchange, needsAuthentication, nameof(ISubscribeOrderBookSocket.SubscribeToOrderBookUpdatesAsync), _defaultParameterRules)
        {
            DepthSupport = new SharedDepthSupport(limits, fullDepthSupported);
        }

        /// <summary>
        /// Get the supported depth best matching the requested minimal depth. Note that a lower depth may be returned if there is no better alternative
        /// </summary>
        /// <param name="minDepth">Min depth of the book, or null to check for full depth support</param>
        public int? GetSupportedDepth(int minDepth) => DepthSupport.GetSupportedDepth(minDepth);

        /// <summary>
        /// Validate a request
        /// </summary>
        public override Error? ValidateRequest(SubscribeOrderBookRequest request, ISubscribeOrderBookSocket client)
        {
            var error = base.ValidateRequest(request, client);
            if (error != null)
                return error;

            if (request.Limit != null && !SupportedLimits.Contains(request.Limit.Value))
                return ArgumentError.Invalid(nameof(SubscribeOrderBookRequest.Limit), "Limit not supported");

            return null;
        }
    }
}
