using Moq;
using NUnit.Framework;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace CryptoExchange.Net.UnitTests
{
    [TestFixture]
    internal class SharedParametersTests
    {
        [TestCase(null)]
        [TestCase(1)]
        [TestCase(1000)]
        public void PaginatedRequestAcceptsOmittedLimitAndInclusiveBounds(int? limit)
        {
            var options = new GetLedgerOptions("A", true, true, true, 1000);
            var client = Mock.Of<IGetLedgerRest>(x => x.Authenticated);

            Assert.That(options.ValidateRequest(new GetLedgerRequest(limit: limit), client), Is.Null);
        }

        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(1001)]
        public void PaginatedRequestRejectsOutOfRangeLimit(int limit)
        {
            var options = new GetLedgerOptions("A", true, true, true, 1000);
            var client = Mock.Of<IGetLedgerRest>(x => x.Authenticated);

            var error = options.ValidateRequest(new GetLedgerRequest(limit: limit), client);

            Assert.That(error, Is.TypeOf<ArgumentError>());
            Assert.That(error!.Message, Does.Contain(nameof(GetLedgerRequest.Limit)));
        }

        [Test]
        public void KlinesRespectBothPageSizeAndTotalDataLimits()
        {
            var options = new GetKlinesOptions("A", true, true, true, 50, false);
            options.InitializeSupportedTradingModes([TradingMode.Spot]);
            var client = Mock.Of<IGetKlinesRest>();
            var symbol = new SharedSymbol(TradingMode.Spot, "ETH", "USDT");
            var request = new GetKlinesRequest(symbol, SharedKlineInterval.OneMinute, limit: 51);

            Assert.That(options.ValidateRequest(request, client), Is.TypeOf<ArgumentError>());
            options.MaxLimit = 100;
            Assert.That(options.ValidateRequest(request, client), Is.Null);
            options.MaxTotalDataPoints = 50;
            Assert.That(options.ValidateRequest(request, client), Is.TypeOf<ArgumentError>());
        }

        [Test]
        public void PaginatedOptionsAllowRequestsWithoutALimitProperty()
        {
            var options = new GetFundingInfoOptions("A", false, false, false, 1, false);
            options.InitializeSupportedTradingModes([TradingMode.PerpetualLinear]);
            var request = new GetFundingInfoRequest(new SharedSymbol(TradingMode.PerpetualLinear, "ETH", "USDT"));

            Assert.That(options.ValidateRequest(request, Mock.Of<IGetFundingInfoRest>()), Is.Null);
        }

        [Test]
        public void OverridesOnlyReplaceAffectedRules()
        {
            var defaults = new GetDepositHistoryOptions("A", true, true, true, 100).ParameterRules;
            var empty = new GetDepositHistoryOptions("B", true, true, true, 100) { ParameterRuleOverrides = [] };
            var custom = new GetDepositHistoryOptions("C", true, true, true, 100)
            {
                ParameterRuleOverrides = [new(nameof(GetDepositsRequest.Asset), RequestParameterSupport.Required, "Custom")]
            };

            Assert.That(empty.ParameterRules, Is.SameAs(defaults));
            var asset = defaults.Single(x => x.Name == nameof(GetDepositsRequest.Asset));
            var changed = custom.ParameterRules.Single(x => x.Name == asset.Name);
            Assert.That(asset.Support, Is.EqualTo(RequestParameterSupport.Optional));
            Assert.That(changed.DefaultSupport, Is.EqualTo(asset.Support));
            Assert.That(changed.Support, Is.EqualTo(RequestParameterSupport.Required));
            Assert.That(changed.Description, Is.EqualTo("Custom"));
            foreach (var rule in defaults.Where(x => x != asset))
                Assert.That(custom.ParameterRules.Single(x => x.Name == rule.Name), Is.SameAs(rule));

            Assert.Throws<NotSupportedException>(() => ((IList<RequestParameterDescription>)defaults)[0] = changed);
            Assert.Throws<ArgumentException>(() => new GetAssetOptions("A", true)
            {
                ParameterRuleOverrides = [new("Unknown", RequestParameterSupport.Required)]
            });
        }

        [Test]
        public void ValidationUsesSharedDefaultsUntilPublicRulesAreAccessed()
        {
            var options = new GetAssetOptions("A", false);
            var other = new GetAssetOptions("B", false);
            var client = Mock.Of<IGetAsset>();
            var request = new GetAssetRequest(null!);

            Assert.That(options.ValidateRequest(request, client), Is.Not.Null);
            Assert.That(options.ParameterRules, Is.SameAs(other.ParameterRules));

            RequestParameterDescription[] rules = options.RequestParameterRules;
            Assert.That(rules, Is.SameAs(options.RequestParameterRules));
            Assert.That(rules[0], Is.Not.SameAs(other.ParameterRules[0]));
            rules[0] = new RequestParameterDescription(RequestParameterSupport.Optional,
                nameof(GetAssetRequest.Asset), typeof(string), "Asset", "BTC");

            Assert.That(options.ValidateRequest(request, client), Is.Null);
            Assert.That(other.ValidateRequest(request, client), Is.Not.Null);
        }

        [Test]
        public void LegacyViewExposesOnlyInstanceOwnedOverrides()
        {
            var options = new GetDepositHistoryOptions("A", true, true, true, 100)
            {
                ParameterRuleOverrides = [new(nameof(GetDepositsRequest.Asset), RequestParameterSupport.Required, "Custom")]
            };
            var legacy = options.RequiredOptionalParameters.Single();
            var rule = options.RequestParameterRules.Single(x => x.Name == nameof(GetDepositsRequest.Asset));
            Assert.That(legacy, Is.SameAs(rule));
            Assert.That(rule.Description, Is.EqualTo("Custom"));
            Assert.That(rule.DefaultSupport, Is.EqualTo(RequestParameterSupport.Optional));
            Assert.That(rule.Support, Is.EqualTo(RequestParameterSupport.Required));
        }

        [Test]
        public void MutableExampleValuesAreIsolated()
        {
            var options = new SubscribeTradeOptions("A", false);
            var other = new SubscribeTradeOptions("B", false);
            var rule = options.RequestParameterRules.Single(x => x.Name == nameof(SubscribeTradeRequest.Symbols));
            var example = (SharedSymbol[])rule.ExampleValue;
            example[0].BaseAsset = "SOL";
            rule.Description = "Changed";
            rule.Aliases = ["Markets"];
            rule.Aliases[0] = "Pairs";

            var original = other.RequestParameterRules.Single(x => x.Name == rule.Name);
            Assert.That(((SharedSymbol[])rule.ExampleValue)[0].BaseAsset, Is.EqualTo("SOL"));
            Assert.That(((SharedSymbol[])original.ExampleValue)[0].BaseAsset, Is.EqualTo("ETH"));
            Assert.That(original.Description, Is.Not.EqualTo(rule.Description));
            Assert.That(original.Aliases, Is.Empty);
        }

        [Test]
        public void ConcurrentReadersGetTheSameMutableArray()
        {
            var options = new GetAssetOptions("A", false);
            var results = new RequestParameterDescription[32][];
            Parallel.For(0, results.Length, i => results[i] = options.RequestParameterRules);
            Assert.That(results, Is.All.SameAs(options.RequestParameterRules));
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
