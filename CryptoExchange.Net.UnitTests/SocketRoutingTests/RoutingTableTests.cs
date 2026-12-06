using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using CryptoExchange.Net.Sockets.Interfaces;
using CryptoExchange.Net.UnitTests.Implementations;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CryptoExchange.Net.UnitTests.SocketRoutingTests
{
    [TestFixture]
    public class RoutingTableTests
    {
        [Test]
        public void Update_Should_CreateEntriesPerTypeIdentifier_WithCorrectDeserializationTypeAndHandlers()
        {
            // arrange
            var processor1 = new TestMessageProcessor(
                1,
                MessageRouter.Create(
                    MessageRoute.CreateForEvent<string>("type1", (_, _, _, _) => null),
                    MessageRoute.CreateForEvent<string>("type1", "topic1", (_, _, _, _) => null)));

            var processor2 = new TestMessageProcessor(
                2,
                MessageRouter.Create(
                    MessageRoute.CreateForEvent<int>("type2", "topic2", (_, _, _, _) => null)));

            var table = new RoutingTable();

            // act
            table.Update(new IMessageProcessor[] { processor1, processor2 });

            var type1Entry = table.GetRouteTableEntry("type1");
            var type2Entry = table.GetRouteTableEntry("type2");
            var missingEntry = table.GetRouteTableEntry("missing");

            // assert
            Assert.That(type1Entry, Is.Not.Null);
            Assert.That(type2Entry, Is.Not.Null);
            Assert.That(missingEntry, Is.Null);

            Assert.That(type1Entry!.DeserializationType, Is.EqualTo(typeof(string)));
            Assert.That(type1Entry.IsStringOutput, Is.True);
            Assert.That(type1Entry.Handlers, Has.Count.EqualTo(1));
            Assert.That(type1Entry.Handlers.Single(), Is.SameAs(processor1));

            Assert.That(type2Entry!.DeserializationType, Is.EqualTo(typeof(int)));
            Assert.That(type2Entry.IsStringOutput, Is.False);
            Assert.That(type2Entry.Handlers, Has.Count.EqualTo(1));
            Assert.That(type2Entry.Handlers.Single(), Is.SameAs(processor2));
        }

        [Test]
        public void Update_Should_AddMultipleProcessors_ForSameTypeIdentifier()
        {
            // arrange
            var processor1 = new TestMessageProcessor(
                1,
                MessageRouter.Create(
                    MessageRoute.CreateForEvent<string>("type1", (_, _, _, _) => null)));

            var processor2 = new TestMessageProcessor(
                2,
                MessageRouter.Create(
                    MessageRoute.CreateForEvent<string>("type1", "topic1", (_, _, _, _) => null)));

            var table = new RoutingTable();

            // act
            table.Update(new IMessageProcessor[] { processor1, processor2 });
            var entry = table.GetRouteTableEntry("type1");

            // assert
            Assert.That(entry, Is.Not.Null);
            Assert.That(entry!.DeserializationType, Is.EqualTo(typeof(string)));
            Assert.That(entry.Handlers, Has.Count.EqualTo(2));
            Assert.That(entry.Handlers, Does.Contain(processor1));
            Assert.That(entry.Handlers, Does.Contain(processor2));
        }

        [Test]
        public void Update_Should_ReplacePreviousEntries()
        {
            // arrange
            var initialProcessor = new TestMessageProcessor(
                1,
                MessageRouter.Create(
                    MessageRoute.CreateForEvent<string>("type1", (_, _, _, _) => null)));

            var replacementProcessor = new TestMessageProcessor(
                2,
                MessageRouter.Create(
                    MessageRoute.CreateForEvent<int>("type2", (_, _, _, _) => null)));

            var table = new RoutingTable();
            table.Update(new IMessageProcessor[] { initialProcessor });

            // act
            table.Update(new IMessageProcessor[] { replacementProcessor });

            var oldEntry = table.GetRouteTableEntry("type1");
            var newEntry = table.GetRouteTableEntry("type2");

            // assert
            Assert.That(oldEntry, Is.Null);
            Assert.That(newEntry, Is.Not.Null);
            Assert.That(newEntry!.DeserializationType, Is.EqualTo(typeof(int)));
            Assert.That(newEntry.Handlers, Has.Count.EqualTo(1));
            Assert.That(newEntry.Handlers.Single(), Is.SameAs(replacementProcessor));
        }

        [Test]
        public void Update_WithEmptyProcessors_Should_ClearEntries()
        {
            // arrange
            var processor = new TestMessageProcessor(
                1,
                MessageRouter.Create(
                    MessageRoute.CreateForEvent<string>("type1", (_, _, _, _) => null)));

            var table = new RoutingTable();
            table.Update(new IMessageProcessor[] { processor });

            // act
            table.Update(Array.Empty<IMessageProcessor>());

            // assert
            Assert.That(table.GetRouteTableEntry("type1"), Is.Null);
        }

        [Test]
        public void TypeRoutingCollection_Should_SetIsStringOutput_BasedOnDeserializationType()
        {
            // arrange & act
            var stringCollection = new TypeRoutingCollection(typeof(string));
            var intCollection = new TypeRoutingCollection(typeof(int));

            // assert
            Assert.That(stringCollection.IsStringOutput, Is.True);
            Assert.That(stringCollection.DeserializationType, Is.EqualTo(typeof(string)));
            Assert.That(stringCollection.Handlers, Is.Empty);

            Assert.That(intCollection.IsStringOutput, Is.False);
            Assert.That(intCollection.DeserializationType, Is.EqualTo(typeof(int)));
            Assert.That(intCollection.Handlers, Is.Empty);
        }

        [TestCase("BTC", "btc,query,all,mixed-all,mixed-btc")]
        [TestCase("ETH", "query,all,mixed-all,eth")]
        [TestCase("btc", "query,all,mixed-all")]
        [TestCase(null, "query,all,mixed-all")]
        public void Handle_Should_VisitMatchingAndUnfilteredProcessors_InRegistrationOrder(string? topic, string expected)
        {
            var calls = new List<string>();
            var btc = CreateSubscription(CreateRoute("BTC", "btc"));
            var query = new TestQuery(new TestSocketMessage { Id = 1 }, false)
            {
                MessageRouter = MessageRouter.CreateForQuery<string, TestSocketMessage>("trade", (_, _, _, _) =>
                {
                    calls.Add("query");
                    return CallResult.Ok(new TestSocketMessage());
                })
            };
            var all = CreateSubscription(CreateRoute(string.Empty, "all"));
            var mixed = CreateSubscription(CreateRoute(null, "mixed-all"), CreateRoute("BTC", "mixed-btc"));
            var eth = CreateSubscription(CreateRoute("ETH", "eth"));
            var table = new RoutingTable();
            table.Update([btc, query, all, mixed, eth]);

            var handled = table.GetRouteTableEntry("trade")!.Handle("trade", topic, null!, DateTime.UtcNow, null, "update");

            Assert.That(handled, Is.True);
            Assert.That(string.Join(",", calls), Is.EqualTo(expected));
            Assert.That(mixed.ConnectionInvocations, Is.EqualTo(1));
            Assert.That(eth.ConnectionInvocations, Is.EqualTo(topic == "ETH" ? 1 : 0));

            MessageRoute CreateRoute(string? filter, string label) =>
                MessageRoute.CreateForEvent<string>("trade", filter, (_, _, _, _) =>
                {
                    calls.Add(label);
                    return CallResult.Ok();
                });

            static TestSubscription<string> CreateSubscription(params MessageRoute[] routes) =>
                new(NullLogger.Instance, _ => { }, false, false) { MessageRouter = MessageRouter.Create(routes) };
        }

        private sealed class TestMessageProcessor : IMessageProcessor
        {
            public int Id { get; }
            public MessageRouter MessageRouter { get; }

            public TestMessageProcessor(int id, MessageRouter messageRouter)
            {
                Id = id;
                MessageRouter = messageRouter;
            }

#pragma warning disable CS0067 // The event is never used, but it's required by the interface
            public event Action? OnMessageRouterUpdated;
#pragma warning restore CS0067
            public bool Handle(string typeIdentifier, string? topicFilter, SocketConnection socketConnection, DateTime receiveTime, string? originalData, object result)
            {
                return true;
            }
        }
    }
}
