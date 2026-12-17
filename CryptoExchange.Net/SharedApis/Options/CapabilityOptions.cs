using CryptoExchange.Net.Objects;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;

namespace CryptoExchange.Net.SharedApis
{
    /// <summary>
    /// Options and description of a Shared API capability.
    /// </summary>
    public abstract class CapabilityOptions
    {
        /// <summary>
        /// Request parameter rules for the capability. The rules differ per exchange API and can be used to
        /// dynamically discover and adjust the request parameters for a capability.
        /// </summary>
        public RequestParameterDescription[] RequestParameterRules
        {
            get
            {
                var rules = ParameterRules;
                if (rules is RequestParameterDescription[] owned)
                    return owned;

                // Publish one mutable array per instance, even when callers discover rules concurrently.
                var copy = rules.Select(rule => rule.Copy()).ToArray();
                var previous = Interlocked.CompareExchange(ref _parameterRules, copy, rules);
                return previous as RequestParameterDescription[] ?? copy;
            }
        }

        // Read-only collections may share descriptions. Arrays are owned by this instance.
        private IReadOnlyList<RequestParameterDescription> _parameterRules;
        internal IReadOnlyList<RequestParameterDescription> ParameterRules => Volatile.Read(ref _parameterRules);

        /// <summary>
        /// Exchange parameter rules for the capability. These are parameters specific to the exchange API and
        /// must be provided in the request via the ExchangeParameters property of the request object.
        /// </summary>
        public ExchangeParameterDescription[] ExchangeParameterRules { get; set; } = [];

        private readonly TradingMode[]? _applicableTradingModes;


        /// <summary>
        /// Deprectaed, use RequestParameterRules instead.
        /// </summary>
        public List<ParameterDescription> RequiredOptionalParameters
        {
            get => RequestParameterRules.Where(x => x.DefaultSupport == RequestParameterSupport.Optional
                                                    && x.Support == RequestParameterSupport.Required)
                                        .Cast<ParameterDescription>()
                                        .ToList();
        }

        /// <summary>
        /// Deprectaed, use ExchangeParameterRules instead.
        /// </summary>
        public List<ParameterDescription> RequiredExchangeParameters
        {
            get => ExchangeParameterRules.Where(x => x.Requirement == ExchangeParameterRequirement.Required).Cast<ParameterDescription>().ToList();
        }
        /// <summary>
        /// Deprectaed, use ExchangeParameterRules instead.
        /// </summary>
        public List<ParameterDescription> OptionalExchangeParameters
        {
            get => ExchangeParameterRules.Where(x => x.Requirement == ExchangeParameterRequirement.Optional).Cast<ParameterDescription>().ToList();
        }

        /// <summary>
        /// Whether this accepts multiple symbols (Only applicable to request requiring symbol parameters)
        /// </summary>
        public bool SupportsMultipleSymbols { get; set; } = false;
        /// <summary>
        /// The max number of symbols which can be passed in a call (Only applicable to request requiring symbol parameters)
        /// </summary>
        public int? MaxSymbolCount { get; set; }
        /// <summary>
        /// Exchange
        /// </summary>
        public string Exchange { get; set; }
        /// <summary>
        /// Operation name
        /// </summary>
        public string OperationName { get; set; }
        /// <summary>
        /// Exchange specific additional info
        /// </summary>
        public string? RequestNotes { get; set; }
        /// <summary>
        /// Whether the call requires authentication
        /// </summary>
        public bool NeedsAuthentication { get; set; }
        /// <summary>
        /// Whether the call is supported. If false the exchange API does not support this operation.
        /// </summary>
        public bool Supported { get; set; } = true;
        /// <summary>
        /// Trading modes supported by this capability on the containing Shared API.
        /// </summary>
        public TradingMode[] SupportedTradingModes { get; private set; } = [];
        /// <summary>
        /// Implementation-specific overrides for the default request parameter rules.
        /// </summary>
        public RequestParameterRuleOverride[] ParameterRuleOverrides
        {
            init
            {
                _parameterRules = CombineParameters(_parameterRules, value);
            }
        }
        /// <summary>
        /// Optional implementation-specific restriction of the trading modes supported by this capability.
        /// The final supported modes are the intersection of this value, the modes applicable to the capability,
        /// and the modes supported by the containing Shared API.
        /// </summary>
        public TradingMode[]? SupportedTradingModeOverrides { private get; init; }
        /// <summary>
        /// Description of the endpoint
        /// </summary>
        public abstract string Description { get; }
        /// <summary>
        /// The type of the capability
        /// </summary>
        public abstract Type CapabilityType { get; }

        /// <summary>
        /// ctor
        /// </summary>
        public CapabilityOptions(
            string exchange,
            string operationName,
            bool needAuthentication,
            IEnumerable<RequestParameterDescription> defaultParameterRules,
            IEnumerable<TradingMode>? applicableTradingModes = null)
        {
            Exchange = exchange;
            OperationName = operationName;
            NeedsAuthentication = needAuthentication;

            _parameterRules = defaultParameterRules is DefaultParameterRules defaults
                ? defaults
                : defaultParameterRules.Select(rule => rule.Copy()).ToArray();

            _applicableTradingModes = applicableTradingModes?.Distinct().ToArray();
        }

        internal void InitializeSupportedTradingModes(TradingMode[] apiSupportedTradingModes)
        {
            IEnumerable<TradingMode> supportedModes = apiSupportedTradingModes;
            if (_applicableTradingModes != null)
                supportedModes = supportedModes.Intersect(_applicableTradingModes);
            if (SupportedTradingModeOverrides != null)
                supportedModes = supportedModes.Intersect(SupportedTradingModeOverrides);

            SupportedTradingModes = supportedModes.Distinct().ToArray();
        }

        private static IReadOnlyList<RequestParameterDescription> CombineParameters(
            IReadOnlyList<RequestParameterDescription> defaultParameters,
            RequestParameterRuleOverride[] overrideParameters)
        {
            if (overrideParameters.Length == 0)
                return defaultParameters;

            var result = defaultParameters.ToArray();

            foreach (var item in overrideParameters)
            {
                var index = Array.FindIndex(result,
                    x => x.Name == item.ParameterName);

                if (index == -1)
                {
                    throw new ArgumentException(
                        $"No default request parameter rule exists for " +
                        $"`{item.ParameterName}`");
                }

                result[index] = result[index].WithOverride(item);
            }

            return Array.AsReadOnly(result);
        }

        /// <summary>
        /// Validate a request
        /// </summary>
        /// <param name="exchangeParameters">Provided exchange parameters</param>
        /// <param name="tradingMode">Request trading mode</param>
        /// <param name="supportedTradingModes">Supported trading modes</param>
        /// <returns></returns>
        public virtual Error? ValidateRequest(ExchangeParameters? exchangeParameters, TradingMode? tradingMode, TradingMode[] supportedTradingModes)
        {
            if (!Supported)
                return ArgumentError.Invalid("Operation", $"Operation {Exchange} {OperationName} is not supported by the API");

            if (tradingMode != null && !supportedTradingModes.Contains(tradingMode.Value))
                return ArgumentError.Invalid("TradingMode", $"TradingMode.{tradingMode} is not supported, supported types: {string.Join(", ", supportedTradingModes)}");

            foreach (var param in RequiredExchangeParameters)
            {
                var hasValue = ExchangeParameters.HasValue(exchangeParameters, Exchange, param.Name, param.ValueType)
                    || param.Aliases.Any(x => ExchangeParameters.HasValue(exchangeParameters, Exchange, x, param.ValueType));
                if (!hasValue)
                {
                    if (param.Aliases.Length == 0)
                        return ArgumentError.Invalid(param.Name, $"Exchange parameter `{param.Name}` for exchange `{Exchange}` should be provided. Example: {param.ExampleValue}");
                    else
                        return ArgumentError.Invalid(string.Join("/", [param.Name, .. param.Aliases]), $"One of exchange parameters `{string.Join(", ", [param.Name, .. param.Aliases])}` for exchange `{Exchange}` should be provided. Example: {param.ExampleValue}");
                }
            }

            return null;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"{OperationName}");
            if (!Supported)
            {
                sb.AppendLine(" NOT SUPPORTED");
                return sb.ToString();
            }

            sb.AppendLine($"{Description}");
            if (!string.IsNullOrEmpty(RequestNotes))
            {
                sb.Append("  Notes:                          ");
                sb.AppendLine(RequestNotes);
            }
            var rules = ParameterRules;
            if (rules.Count != 0)
            {
                sb.AppendLine($"  Request parameters:");
                foreach (var param in rules)
                    sb.AppendLine($"    {param}");
            }
            if (ExchangeParameterRules.Any())
            {
                sb.AppendLine($"  Exchange specific parameters:");
                foreach (var param in ExchangeParameterRules)
                    sb.AppendLine($"    {param}");
            }
            sb.Append("  Needs authentication:           ");
            sb.AppendLine($"{NeedsAuthentication}");
            return sb.ToString();
        }
    }

    /// <summary>
    /// Options and description of a Shared API capability.
    /// </summary>
    public abstract class CapabilityOptions<
#if NET5_0_OR_GREATER
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)]
#endif
#pragma warning disable CS0618 // Type or member is obsolete
    TRequest, TCapability> : EndpointOptions // Derives from endpoint options for compatibility, but can derive from CapabilityOptions in a later release
#pragma warning restore CS0618 // Type or member is obsolete
            where TRequest : SharedRequest
            where TCapability : ISharedApiCapability
    {
        private static PropertyInfo[] _requestProperties = typeof(TRequest).GetProperties();
        private static readonly ConcurrentDictionary<(string Exchange, string Operation, string Parameter), byte> _loggedUnsupportedParameters = new();

        /// <inheritdoc />
        public override Type CapabilityType => typeof(TCapability);

        /// <summary>
        /// ctor
        /// </summary>
        public CapabilityOptions(
            string exchange,
            bool needsAuthentication,
            string requestName,
            IEnumerable<RequestParameterDescription> defaultParameterRules,
            IEnumerable<TradingMode>? applicableTradingModes = null)
            : base(exchange, requestName, needsAuthentication, defaultParameterRules, applicableTradingModes)
        {
        }

        /// <summary>
        /// Validate a request
        /// </summary>
        /// <param name="request">The request</param>
        /// <param name="client">Containing client</param>
        /// <returns></returns>
        public virtual Error? ValidateRequest(TRequest request, TCapability client)
        {
            if (NeedsAuthentication && !client.Authenticated)
                return new NoApiCredentialsError();

            var rules = ParameterRules;
            for (var i = 0; i < rules.Count; i++)
            {
                var param = rules[i];
                var property = _requestProperties.Single(x => x.Name == param.Name);
                var value = property.GetValue(request);

                if (param.Support == RequestParameterSupport.Required)
                {
                    if (value == null)
                    {
                        return ArgumentError.Invalid(
                            param.Name,
                            $"Request parameter `{param.Name}` for exchange `{Exchange}` is required and should be provided. Example: {param.ExampleValue}");
                    }
                }
                else if (param.Support == RequestParameterSupport.NotSupported)
                {
                    if (value != null)
                    {
                        // For backwards compatibility don't return an error for provided unsupported parameters, only log a warning.
                        // In a future release this will be changed to return an error.
                        //return ArgumentError.Invalid(
                        //    param.Name,
                        //    $"Request parameter `{param.Name}` is not supported by exchange `{Exchange}`");

                        var warningKey = (Exchange, OperationName, param.Name);
                        if (_loggedUnsupportedParameters.TryAdd(warningKey, 0))
                        {
                            LibraryHelpers.StaticLogger?.LogWarning("The parameter {ParamName} has a supplied value for {Exchange}.{CapabilityName}, but is not supported. " +
                                "In a future major release this will return an error. To check supported/required parameters use the option RequestParameterRules.",
                                param.Name, Exchange, OperationName);                            
                        }
                    }
                }
            }

            if (request is SharedSymbolRequest symbolsRequest)
            {
                if (symbolsRequest.Symbols != null)
                {
                    if (!SupportsMultipleSymbols)
                        return ArgumentError.Invalid(nameof(SharedSymbolRequest.Symbols), $"Only a single symbol parameter is allowed, multiple symbols are not supported");

                    if (symbolsRequest.Symbols.Length > MaxSymbolCount)
                        return ArgumentError.Invalid(nameof(SharedSymbolRequest.Symbols), $"Max number of symbols is {MaxSymbolCount} but {symbolsRequest.Symbols.Length} were passed");
                }

            }

            return ValidateRequest(
                request.ExchangeParameters,
                request.TradingMode,
                SupportedTradingModes);
        }
    }
}
