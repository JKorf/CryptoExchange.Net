using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting;
using NUnit.Framework;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace CryptoExchange.Net.UnitTests
{
    [TestFixture]
    public class RequestDefinitionCacheTests
    {
        private const string Host = "https://example.com";

        [Test]
        public void FullCacheKeepsExistingDefinitionsAndSkipsNewOnes()
        {
            var cache = new RequestDefinitionCache();
            var first = cache.GetOrCreate(HttpMethod.Get, Host, "orders/0");
            for (var i = 1; i < 256; i++)
                cache.GetOrCreate(HttpMethod.Get, Host, $"orders/{i}");

            var overflow = cache.GetOrCreate(HttpMethod.Get, Host, "orders/256");
            Assert.That(cache.GetOrCreate(HttpMethod.Get, Host, "orders/256"), Is.Not.SameAs(overflow));
            Assert.That(cache.GetOrCreate(HttpMethod.Get, Host, "orders/0"), Is.SameAs(first));
        }

        [Test]
        public void ConcurrentRequestsRetainExactly256DistinctDefinitions()
        {
            var cache = new RequestDefinitionCache();
            var definitions = new RequestDefinition[1024];
            Parallel.For(0, definitions.Length, i =>
                definitions[i] = cache.GetOrCreate(HttpMethod.Get, Host, $"/orders/{i}"));

            Assert.That(definitions.Count(d => ReferenceEquals(d,
                cache.GetOrCreate(HttpMethod.Get, Host, d.Path))), Is.EqualTo(256));
        }

        [Test]
        public void BypassSkipsLookupAndStorageWithoutChangingResponseCaching()
        {
            var cache = new RequestDefinitionCache();
            var gate = new RateLimitGate("Test");
            var bypassed = cache.GetOrCreate(HttpMethod.Get, Host, "orders", cacheDefinition: false);
            var cached = cache.GetOrCreate(HttpMethod.Get, Host, "orders", gate, 3, true);
            Assert.That(cached, Is.Not.SameAs(bypassed));

            var fresh = cache.GetOrCreate(HttpMethod.Get, Host, "orders", gate, 5, true, cacheDefinition: false);
            Assert.That(fresh.Weight, Is.EqualTo(5));
            Assert.That(fresh.PreventCaching, Is.False);
            Assert.That(cache.GetOrCreate(HttpMethod.Get, Host, "orders", gate), Is.SameAs(cached));
        }

        [Test]
        public void BypassIgnoresSharedIdentifierAndPreservesOptions()
        {
            var cache = new RequestDefinitionCache();
            var cached = cache.GetOrCreate(HttpMethod.Get, Host, "orders/1", null, 1, true, identifier: "order");
            var fresh = cache.GetOrCreate(HttpMethod.Get, Host, "orders/2", null, 1, true,
                allowEmptyResponse: true, preventCaching: true, identifier: "order", cacheDefinition: false);

            Assert.That(fresh.FullUrl, Is.EqualTo(Host + "/orders/2"));
            Assert.That(fresh.AllowEmptyResponse, Is.True);
            Assert.That(fresh.PreventCaching, Is.True);
            Assert.That(cache.GetOrCreate(HttpMethod.Get, Host, "orders/1", null, 1, true, true,
                identifier: "order"), Is.SameAs(cached));
        }
    }
}
