using System;
using CryptoExchange.Net.OrderBook.V2;
using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using Moq;
using NUnit.Framework;

namespace CryptoExchange.Net.UnitTests
{
    [TestFixture]
    public class ClientOrderBookTests
    {
        private class TestableClientOrderBook : ClientOrderBook
        {
            public TestableClientOrderBook()
                : base(null, new SharedSymbol(TradingMode.Spot, "BTC", "USD"), new BookConfig(null, null),
                    BookDataType.SnapshotStream, snapshotApi: Mock.Of<ISubscribeOrderBookSocket>())
            {
                _asks.Add(10.01m, 1m);
                _asks.Add(10.05m, 2m);
                _asks.Add(10.06m, 4m);
                _asks.Add(10.10m, 8m);
                _asks.Add(10.16m, 16m);

                _bids.Add(9.99m, 1m);
                _bids.Add(9.95m, 2m);
                _bids.Add(9.94m, 4m);
                _bids.Add(9.90m, 8m);
                _bids.Add(9.84m, 16m);
            }
        }

        [Test]
        public void GetLevelsMergesBothSidesAndIncludesTheFullLastBucket()
        {
            var book = new TestableClientOrderBook();

            var snapshot = book.GetLevels(2, 0.05m);

            Assert.That(snapshot.Asks.Keys, Is.EqualTo(new[] { 10.05m, 10.10m }));
            Assert.That(snapshot.Asks.Values, Is.EqualTo(new[] { 3m, 12m }));
            Assert.That(snapshot.Bids.Keys, Is.EqualTo(new[] { 9.95m, 9.90m }));
            Assert.That(snapshot.Bids.Values, Is.EqualTo(new[] { 3m, 12m }));

            IClientOrderBook unmergedBook = book;
            var unmerged = unmergedBook.GetLevels(2);
            Assert.That(unmerged.Asks.Keys, Is.EqualTo(new[] { 10.01m, 10.05m }));
            Assert.That(unmerged.Bids.Keys, Is.EqualTo(new[] { 9.99m, 9.95m }));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void GetLevelsRejectsNonPositiveMergeSteps(int mergeStep)
        {
            var book = new TestableClientOrderBook();

            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => book.GetLevels(1, mergeStep));

            Assert.That(exception!.ParamName, Is.EqualTo("mergeStep"));
        }
    }
}
