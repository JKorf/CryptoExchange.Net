using CryptoExchange.Net.Objects;
using System;
using System.Linq;
using System.Text;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Options for requesting order book
    /// </summary>
    public class GetOrderBookOptions : CapabilityOptions<GetOrderBookRequest, IGetOrderBook>
    {
        /// <inheritdoc />
        public override string Description => "Retrieve the current order book for a symbol";

        private static readonly RequestParameterDescription[] _defaultParameterRules = new[]
        {
            RequestParameterRule<GetOrderBookRequest>.Required(x => x.Symbol, "The symbol to retrieve the order book for", new SharedSymbol(TradingMode.Spot, "ETH", "USDT")),
            RequestParameterRule<GetOrderBookRequest>.Optional(x => x.Limit, "The maximum order book depth to retrieve", 100),
        };

        /// <summary>
        /// Supported order book depths
        /// </summary>
        public int[]? SupportedLimits { get; set; }

        /// <summary>
        /// The min order book depth
        /// </summary>
        public int? MinLimit { get; set; }
        /// <summary>
        /// The max order book depth
        /// </summary>
        public int? MaxLimit { get; set; }

        /// <summary>
        /// Whether the API supports requesting the full order book
        /// </summary>
        public bool SupportsFull { get; set; }

        /// <summary>
        /// ctor
        /// </summary>
        public GetOrderBookOptions(string exchange, int minLimit, int maxLimit, bool authenticated)
            : this(exchange, false, minLimit, maxLimit, authenticated)
        {
        }

        /// <summary>
        /// ctor
        /// </summary>
        public GetOrderBookOptions(string exchange, bool supportsFull, int minLimit, int maxLimit, bool authenticated) 
            : base(exchange, authenticated, nameof(IGetOrderBookRest.GetOrderBookAsync), _defaultParameterRules)
        {
            MinLimit = minLimit;
            MaxLimit = maxLimit;
            SupportsFull = supportsFull;
        }

        /// <summary>
        /// ctor
        /// </summary>
        public GetOrderBookOptions(string exchange, int[] supportedLimits, bool authenticated)
            : this(exchange, false, supportedLimits, authenticated)
        {
        }

        /// <summary>
        /// ctor
        /// </summary>
        public GetOrderBookOptions(string exchange, bool supportsFull, int[] supportedLimits, bool authenticated) 
            : base(exchange, authenticated, nameof(IGetOrderBookRest.GetOrderBookAsync), _defaultParameterRules)
        {
            SupportedLimits = supportedLimits;
            SupportsFull = supportsFull;
        }

        /// <inheritdoc />
        public override Error? ValidateRequest(GetOrderBookRequest request, IGetOrderBook client)
        {
            var error = base.ValidateRequest(request, client);
            if (error != null)
                return error;

            if (request.Limit == null)
                return base.ValidateRequest(request, client);

            if (MaxLimit.HasValue && request.Limit.Value > MaxLimit)
                return ArgumentError.Invalid(nameof(GetOrderBookRequest.Limit), $"Max limit is {MaxLimit}");

            if (MinLimit.HasValue && request.Limit.Value < MinLimit)
                return ArgumentError.Invalid(nameof(GetOrderBookRequest.Limit), $"Min limit is {MinLimit}");

            if (SupportedLimits != null && !SupportedLimits.Contains(request.Limit.Value))
                return ArgumentError.Invalid(nameof(GetOrderBookRequest.Limit), $"Limit should be one of " + string.Join(", ", SupportedLimits));

            return null;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            var sb = new StringBuilder(base.ToString());
            sb.AppendLine($"  Supported limit values:         [{(SupportedLimits != null ? string.Join(", ", SupportedLimits) : $"{MinLimit}..{MaxLimit}")}]");
            return sb.ToString();
        }
    }
}
