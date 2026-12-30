using CryptoExchange.Net.Objects;
using System;
using System.Text;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Options for requesting funding info
    /// </summary>
    public class GetFundingInfoOptions : CapabilityOptions<GetFundingInfoRequest, IGetFundingInfoRest>
    {
        /// <inheritdoc />
        public override string Description => "Retrieve the current funding info for a symbol";

        private static readonly DefaultParameterRules _defaultParameterRules = new(
        [
            RequestParameterRule<GetFundingInfoRequest>.Required(x => x.Symbol, "The symbol", new SharedSymbol(TradingMode.PerpetualLinear, "ETH", "USDT")),
        ]);

        /// <summary>
        /// ctor
        /// </summary>
        public GetFundingInfoOptions(string exchange, bool needsAuthentication) 
            : base(exchange, needsAuthentication, nameof(IGetFundingInfoRest.GetFundingInfoAsync), _defaultParameterRules, SharedTradingModeSets.Perpetual)
        {
        }
    }
}
