using System.Text;
using System.Text.Json;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using NUnit.Framework;

namespace CryptoExchange.Net.UnitTests.ConverterTests;

[TestFixture]
public class JsonSocketMessageHandlerTests
{
    [TestCase("{\"kind\":\"error\",\"payload\":1}", "forced-error")]
    [TestCase("{\"payload\":1,\"kind\":\"error\"}", "forced-error")]
    [TestCase("{\"kind\":\"update\",\"payload\":1}", "generic")]
    [TestCase("{\"kind\":\"error\"}", "forced-error")]
    public void ConstrainedForceEvaluatorTakesPriority(string json, string expected)
    {
        var handler = new MessageHandler();

        var actual = handler.GetTypeIdentifier(Encoding.UTF8.GetBytes(json), null);

        Assert.That(actual, Is.EqualTo(expected));
    }

    private sealed class MessageHandler : JsonSocketMessageHandler
    {
        public override JsonSerializerOptions Options { get; } = new();

        protected override MessageTypeDefinition[] TypeEvaluators { get; } =
        [
            new()
            {
                Fields = [new PropertyFieldReference("kind"), new PropertyFieldReference("payload")],
                StaticIdentifier = "generic"
            },
            new()
            {
                Fields = [new PropertyFieldReference("kind").WithEqualConstraint("error")],
                StaticIdentifier = "forced-error",
                ForceIfFound = true
            }
        ];
    }
}
