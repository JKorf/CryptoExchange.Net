using NUnit.Framework;
using CryptoExchange.Net.SharedApis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CryptoExchange.Net.UnitTests
{
    [TestFixture]
    internal class SharedParametersTests
    {
        [Test]
        public void OverridesOnlyReplaceAffectedRules()
        {
            var defaults = new GetDepositHistoryOptions("A", true, true, true, 100).RequestParameterRules;
            var empty = new GetDepositHistoryOptions("B", true, true, true, 100) { ParameterRuleOverrides = [] };
            var custom = new GetDepositHistoryOptions("C", true, true, true, 100)
            {
                ParameterRuleOverrides = [new(nameof(GetDepositsRequest.Asset), RequestParameterSupport.Required, "Custom")]
            };

            Assert.That(empty.RequestParameterRules, Is.SameAs(defaults));
            var asset = defaults.Single(x => x.Name == nameof(GetDepositsRequest.Asset));
            var changed = custom.RequestParameterRules.Single(x => x.Name == asset.Name);
            Assert.That(asset.Support, Is.EqualTo(RequestParameterSupport.Optional));
            Assert.That(changed.DefaultSupport, Is.EqualTo(asset.Support));
            Assert.That(changed.Support, Is.EqualTo(RequestParameterSupport.Required));
            Assert.That(changed.Description, Is.EqualTo("Custom"));
            foreach (var rule in defaults.Where(x => x != asset))
                Assert.That(custom.RequestParameterRules.Single(x => x.Name == rule.Name), Is.SameAs(rule));

            Assert.Throws<NotSupportedException>(() => ((IList<RequestParameterDescription>)defaults)[0] = changed);
            Assert.Throws<ArgumentException>(() => new GetAssetOptions("A", true)
            {
                ParameterRuleOverrides = [new("Unknown", RequestParameterSupport.Required)]
            });
        }

        [Test]
        public void MutableExampleValuesAreIsolated()
        {
            var symbols = new[] { new SharedSymbol(TradingMode.Spot, "ETH", "USDT") };
            var rule = new RequestParameterDescription(RequestParameterSupport.Optional,
                "Symbols", typeof(SharedSymbol[]), "Symbols", symbols);
            symbols[0].BaseAsset = "BTC";
            var example = (SharedSymbol[])rule.ExampleValue;
            Assert.That(example[0].BaseAsset, Is.EqualTo("ETH"));
            example[0].BaseAsset = "SOL";
            Assert.That(((SharedSymbol[])rule.ExampleValue)[0].BaseAsset, Is.EqualTo("ETH"));
        }

        [Test]
        public void AllSharedAPIOptions_ShouldListAllDefaultParametersInRequestParameterRules()
        {
            var failures = new List<string>();

            var optionsTypes = typeof(CapabilityOptions).Assembly
                .GetTypes()
                .Where(x => x.IsClass
                            && !x.IsAbstract
                            && typeof(CapabilityOptions).IsAssignableFrom(x))
                .OrderBy(x => x.FullName)
                .ToArray();

            foreach (var optionsType in optionsTypes)
            {
                var genericOptionsType = GetGenericOptionsType(optionsType);
                if (genericOptionsType == null)
                {
                    if (optionsType == typeof(ClosePositionOptions))
                        continue;

                    failures.Add($"{optionsType.Name}: unable to determine request type");
                    continue;
                }

                var requestType = genericOptionsType.GetGenericArguments()[0];
                var defaultRulesField = GetDefaultParameterRulesField(optionsType);
                if (defaultRulesField == null)
                {
                    failures.Add($"{optionsType.Name}: no _defaultParameterRules field found");
                    continue;
                }

                var rules = (IReadOnlyList<RequestParameterDescription>?)defaultRulesField.GetValue(null);
                if (rules == null)
                {
                    failures.Add($"{optionsType.Name}: _defaultParameterRules is null");
                    continue;
                }

                var constructorParameterNames = requestType
                    .GetConstructors(BindingFlags.Instance | BindingFlags.Public)
                    .SelectMany(x => x.GetParameters())
                    .Where(x => !string.Equals(
                        x.Name,
                        "exchangeParameters",
                        StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.Name!)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var parameterProperties = requestType
                    .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                    .Where(x => x.DeclaringType == requestType
                                || constructorParameterNames.Contains(x.Name))
                    .Where(x => x.Name != nameof(SharedRequest.ExchangeParameters))
                    .Select(x => x.Name)
                    .OrderBy(x => x)
                    .ToArray();

                var ruleNames = rules
                    .Select(x => x.Name)
                    .ToHashSet(StringComparer.Ordinal);

                foreach (var parameterProperty in parameterProperties)
                {
                    if (!ruleNames.Contains(parameterProperty))
                    {
                        failures.Add(
                            $"{optionsType.Name}: request property " +
                            $"{requestType.Name}.{parameterProperty} has no default request parameter rule");
                    }
                }
            }

            Assert.That(
                failures,
                Is.Empty,
                $"Missing default request parameter rules:{Environment.NewLine}" +
                string.Join(Environment.NewLine, failures));
        }

        [Test]
        public void RequiredExchangeParameter_ShouldAcceptNameOrAnyAlias()
        {
            const string exchange = "TestExchange";
            var options = new GetTickerOptions(exchange)
            {
                ExchangeParameterRules =
                [
                    ExchangeParameterRule.Required(
                        "Parameter",
                        "Test parameter",
                        1,
                        "Alias1",
                        "Alias2")
                ]
            };

            var missingResult = options.ValidateRequest(null, null, [TradingMode.Spot]);
            var nameResult = options.ValidateRequest(
                new ExchangeParameters(new ExchangeParameter(exchange, "Parameter", 1)),
                null,
                [TradingMode.Spot]);
            var firstAliasResult = options.ValidateRequest(
                new ExchangeParameters(new ExchangeParameter(exchange, "Alias1", 1)),
                null,
                [TradingMode.Spot]);
            var secondAliasResult = options.ValidateRequest(
                new ExchangeParameters(new ExchangeParameter(exchange, "Alias2", 1)),
                null,
                [TradingMode.Spot]);

            Assert.Multiple(() =>
            {
                Assert.That(missingResult, Is.Not.Null);
                Assert.That(nameResult, Is.Null);
                Assert.That(firstAliasResult, Is.Null);
                Assert.That(secondAliasResult, Is.Null);
            });
        }

        [Test]
        public void RequiredExchangeParameterWithoutAliases_ShouldBeRequired()
        {
            const string exchange = "TestExchange";
            var options = new GetTickerOptions(exchange)
            {
                ExchangeParameterRules =
                [
                    ExchangeParameterRule.Required(
                        "Parameter",
                        "Test parameter",
                        1)
                ]
            };

            var result = options.ValidateRequest(null, null, [TradingMode.Spot]);

            Assert.That(result, Is.Not.Null);
        }

        private static Type? GetGenericOptionsType(Type optionsType)
        {
            for (var type = optionsType; type != null; type = type.BaseType)
            {
                if (type.IsGenericType
                    && type.GetGenericTypeDefinition() == typeof(CapabilityOptions<,>))
                    return type;
            }

            return null;
        }

        private static FieldInfo? GetDefaultParameterRulesField(Type optionsType)
        {
            for (var type = optionsType; type != null; type = type.BaseType)
            {
                var field = type.GetField(
                    "_defaultParameterRules",
                    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (field != null)
                    return field;
            }

            return null;
        }
    }
}
