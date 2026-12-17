using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CryptoExchange.Net.SharedApis
{
    // Only static capability declarations transfer ownership of their arrays directly.
    internal sealed class DefaultParameterRules : ReadOnlyCollection<RequestParameterDescription>
    {
        internal DefaultParameterRules(RequestParameterDescription[] rules) : base(rules) { }
    }

    /// <summary>
    /// Parameter description
    /// </summary>
    public class ParameterDescription
    {
        /// <summary>
        /// Name of the parameter
        /// </summary>
        public string Name { get; }
        /// <summary>
        /// Alternative names for the parameter.
        /// </summary>
        public IReadOnlyList<string> Aliases { get; } = [];
        /// <summary>
        /// Type of the value
        /// </summary>
        public Type ValueType { get; }
        /// <summary>
        /// Parameter description
        /// </summary>
        public string Description { get; }
        /// <summary>
        /// Example value
        /// </summary>
        public object ExampleValue => CopyExample(_exampleValue);

        private readonly object _exampleValue;

        private protected ParameterDescription(ParameterDescription source, string description)
        {
            Name = source.Name;
            Aliases = source.Aliases;
            ValueType = source.ValueType;
            Description = description;
            _exampleValue = source._exampleValue;
        }

        private static object CopyExample(object value) => value switch
        {
            SharedSymbol symbol => symbol with { },
            SharedSymbol[] symbols => symbols.Select(x => x with { }).ToArray(),
            SharedQuantityReference quantity => quantity with { },
            Array array => array.Clone(),
            _ => value
        };

        /// <summary>
        /// Names of the parameter
        /// </summary>
        [Obsolete("Use Name and Aliases instead")]
        public string[] Names
        {
            get => [Name, .. Aliases];
        }


        /// <summary>
        /// ctor
        /// </summary>
        public ParameterDescription(string parameterName, Type valueType, string description, object exampleValue)
        {
            Name = parameterName;
            ValueType = valueType;
            Description = description;
            _exampleValue = CopyExample(exampleValue);
        }

        /// <summary>
        /// ctor
        /// </summary>
        public ParameterDescription(string parameterName, string[] aliases, Type valueType, string description, object exampleValue)
        {
            Name = parameterName;
            Aliases = Array.AsReadOnly(aliases.ToArray());
            ValueType = valueType;
            Description = description;
            _exampleValue = CopyExample(exampleValue);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"[{(Nullable.GetUnderlyingType(ValueType) ?? ValueType).Name}] \"{Name}\" {string.Join(" / ", Aliases.Select(x => $"\"{x}\""))}: {Description}";
        }
    }

    /// <summary>
    /// Request parameter description
    /// </summary>
    public sealed class RequestParameterDescription : ParameterDescription
    {
        /// <summary>
        /// Status defined by the shared request contract.
        /// </summary>
        public RequestParameterSupport DefaultSupport { get; }

        /// <summary>
        /// Status after applying exchange overrides.
        /// </summary>
        public RequestParameterSupport Support { get; }

        /// <summary>
        /// ctor
        /// </summary>
        public RequestParameterDescription(
            RequestParameterSupport support,
            string parameterName,
            Type valueType,
            string description,
            object exampleValue)
            : base(parameterName, valueType, description, exampleValue)
        {
            Support = support;
            DefaultSupport = support;
        }

        private RequestParameterDescription(RequestParameterDescription source, RequestParameterRuleOverride parameterOverride)
            : base(source, parameterOverride.Description ?? source.Description)
        {
            DefaultSupport = source.DefaultSupport;
            Support = parameterOverride.Support;
        }

        internal RequestParameterDescription WithOverride(
            RequestParameterRuleOverride parameterOverride)
            => new(this, parameterOverride);

        /// <inheritdoc />
        public override string ToString()
        {
            return $"[{Support}] [{(Nullable.GetUnderlyingType(ValueType) ?? ValueType).Name}] \"{Name}\" {string.Join(" / ", Aliases.Select(x => $"\"{x}\""))}: {Description}";
        }
    }

    /// <summary>
    /// Exchange-specific parameter description
    /// </summary>
    public class ExchangeParameterDescription : ParameterDescription
    {
        /// <summary>
        /// Requirement for the parameter
        /// </summary>
        public ExchangeParameterRequirement Requirement { get; init; }

        /// <summary>
        /// ctor
        /// </summary>
        public ExchangeParameterDescription(
            ExchangeParameterRequirement requirement,
            string parameterName,
            string[] aliases,
            Type valueType,
            string description,
            object exampleValue)
            : base(parameterName, aliases, valueType, description, exampleValue)
        {
            Requirement = requirement;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"[{Requirement}] [{(Nullable.GetUnderlyingType(ValueType) ?? ValueType).Name}] \"{Name}\" {string.Join(" / ", Aliases.Select(x => $"\"{x}\""))}: {Description}";
        }
    }
}
