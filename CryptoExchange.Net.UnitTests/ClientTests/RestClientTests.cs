using CryptoExchange.Net.Objects;
using NUnit.Framework;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using NUnit.Framework.Legacy;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.RateLimiting.Filters;
using CryptoExchange.Net.RateLimiting.Interfaces;
using System.Text.Json;
using CryptoExchange.Net.UnitTests.Implementations;
using CryptoExchange.Net.Testing;

namespace CryptoExchange.Net.UnitTests.ClientTests
{
    [TestFixture()]
    public class RestClientTests
    {
        [TestCase]
        public async Task RequestingData_Should_ResultInData()
        {
            // arrange
            var client = new TestRestClient();
            var expected = new TestObject() { DecimalData = 1.23M, IntData = 10, StringData = "Some data" };
            var strData = JsonSerializer.Serialize(expected, new JsonSerializerOptions { TypeInfoResolver = new TestSerializerContext() });
            client.ApiClient1.SetNextResponse(strData, System.Net.HttpStatusCode.OK);

            // act
            var result = await client.ApiClient1.GetResponseAsync<TestObject>();

            // assert
            Assert.That(result.Success);
            Assert.That(TestHelpers.AreEqual(expected, result.Data));
        }

        [TestCase("", System.Net.HttpStatusCode.OK, true, true)]
        [TestCase("", System.Net.HttpStatusCode.OK, false, false)]
        [TestCase("", System.Net.HttpStatusCode.BadRequest, true, false)]
        [TestCase(" ", System.Net.HttpStatusCode.OK, true, false)]
        [TestCase("{", System.Net.HttpStatusCode.OK, true, false)]
        [TestCase("{\"intData\":42}", System.Net.HttpStatusCode.OK, true, true)]
        public async Task AllowEmptyResponse_Should_OnlyAcceptEmptySuccessfulBodiesOrValidData(
            string body, System.Net.HttpStatusCode status, bool allowEmptyResponse, bool success)
        {
            using var client = new TestRestClient();
            client.ApiClient1.SetNextResponse(body, status);

            var result = await client.ApiClient1.GetResponseAsync<TestObject?>(allowEmptyResponse: allowEmptyResponse);

            Assert.That(result.Success, Is.EqualTo(success));
            Assert.That(result.ResponseStatusCode, Is.EqualTo(status));
            if (success && body.Length > 0)
                Assert.That(result.Data?.IntData, Is.EqualTo(42));
            else if (success)
                Assert.That(result.Data, Is.Null);
        }

        [TestCase(null)]
        [TestCase("custom")]
        public void RequestDefinitionCache_Should_ReuseConfiguredDefinition(string? identifier)
        {
            var cache = new RequestDefinitionCache();
            var definition = cache.GetOrCreate(HttpMethod.Get, "https://example.com", "/path", null, 0, false, allowEmptyResponse: true, identifier: identifier);
            var cached = cache.GetOrCreate(HttpMethod.Get, "https://example.com", "/path", null, 0, false, identifier: identifier);

            Assert.That(cached, Is.SameAs(definition));
            Assert.That(cached.AllowEmptyResponse, Is.True);
        }

        [TestCase("", null)]
        [TestCase("{\"intData\":42}", 42)]
        public async Task AllowEmptyResponse_Should_HandleUnknownLength(string body, int? expected)
        {
            using var client = new TestRestClient(options => options.OutputOriginalData = false);
            using var stream = new NonSeekableStream(System.Text.Encoding.UTF8.GetBytes(body));
            client.ApiClient1.SetNextResponse(stream, System.Net.HttpStatusCode.OK);

            var result = await client.ApiClient1.GetResponseAsync<TestObject?>(allowEmptyResponse: true);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Data?.IntData, Is.EqualTo(expected));
        }

        private sealed class NonSeekableStream(byte[] data) : System.IO.MemoryStream(data)
        {
            public override bool CanSeek => false;
            public override long Length => throw new NotSupportedException();
        }

        [TestCase]
        public async Task ReceivingInvalidData_Should_ResultInError()
        {
            // arrange
            var client = new TestRestClient();
            client.ApiClient1.SetNextResponse("{\"property\": 123", System.Net.HttpStatusCode.OK);

            // act
            var result = await client.ApiClient1.GetResponseAsync<TestObject>();

            // assert
            ClassicAssert.IsFalse(result.Success);
            Assert.That(result.Error != null);
        }

        [TestCase]
        public async Task ReceivingErrorCode_Should_ResultInError()
        {
            // arrange
            var client = new TestRestClient();
            client.ApiClient1.SetNextResponse("Invalid request", System.Net.HttpStatusCode.BadRequest);

            // act
            var result = await client.ApiClient1.GetResponseAsync<TestObject>();

            // assert
            ClassicAssert.IsFalse(result.Success);
            Assert.That(result.Error != null);
        }

        [TestCase]
        public async Task RateLimitWithoutRetryAfter_Should_NotRetryUsingExpiredDeadline()
        {
            // Arrange: a previous request left its Retry-After deadline on the shared gate.
            using var http = new HttpClient(new RateLimitedHandler());
            using var client = new TestRestApiClient(null, http, new TestRestOptions());
            var gate = new RateLimitGate("Test");
            await gate.SetRetryAfterGuardAsync(DateTime.UtcNow.AddMinutes(-1), RateLimitItemType.Request);

            // Act
            var result = await client.GetResponseAsync<TestObject>(rateLimitGate: gate);

            // Assert
            Assert.That(client.TotalRequestsMade, Is.EqualTo(1), "An expired deadline must not trigger an immediate second request.");
            Assert.That(result.Error, Is.InstanceOf<ServerRateLimitError>());
        }

        private sealed class RateLimitedHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.TooManyRequests));
        }

        [TestCase]
        public async Task ReceivingErrorAndNotParsingError_Should_ResultInFlatError()
        {
            // arrange
            var client = new TestRestClient();
            client.ApiClient1.SetNextResponse("{\"errorMessage\": \"Invalid request\", \"errorCode\": 123}", System.Net.HttpStatusCode.BadRequest);

            // act
            var result = await client.ApiClient1.GetResponseAsync<TestObject>();

            // assert
            ClassicAssert.IsFalse(result.Success);
            Assert.That(result.Error != null);
            Assert.That(result.Error is ServerError);
        }

        [TestCase]
        public async Task ReceivingErrorAndNotParsingErrorAndInvalidJson_Should_ContainData()
        {
            // arrange
            var client = new TestRestClient();
            var response = "<html>...</html>";
            client.ApiClient1.SetNextResponse(response, System.Net.HttpStatusCode.BadRequest);

            // act
            var result = await client.ApiClient1.GetResponseAsync<TestObject>();

            // assert
            ClassicAssert.IsFalse(result.Success);
            Assert.That(result.Error != null);
            Assert.That(result.Error is DeserializeError);
            Assert.That(result.Error!.Message!.Contains(response));
        }

        [TestCase]
        public async Task ReceivingErrorAndParsingError_Should_ResultInParsedError()
        {
            // arrange
            var client = new TestRestClient();
            client.ApiClient1.SetNextResponse("{\"errorMessage\": \"Invalid request\", \"errorCode\": 123}", System.Net.HttpStatusCode.BadRequest);

            // act
            var result = await client.ApiClient1.GetResponseAsync<TestObject>();

            // assert
            ClassicAssert.IsFalse(result.Success);
            Assert.That(result.Error != null);
            Assert.That(result.Error is ServerError);
            Assert.That(result.Error!.ErrorCode == "123");
            Assert.That(result.Error.Message == "Invalid request");
        }

        [TestCase("GET", HttpMethodParameterPosition.InUri)] // No need to test InBody for GET since thats not valid
        [TestCase("POST", HttpMethodParameterPosition.InBody)]
        [TestCase("POST", HttpMethodParameterPosition.InUri)]
        [TestCase("DELETE", HttpMethodParameterPosition.InBody)]
        [TestCase("DELETE", HttpMethodParameterPosition.InUri)]
        [TestCase("PUT", HttpMethodParameterPosition.InUri)]
        [TestCase("PUT", HttpMethodParameterPosition.InBody)]
        public async Task Setting_Should_ResultInOptionsSet(string method, HttpMethodParameterPosition pos)
        {
            // arrange
            // act
            var client = new TestRestClient();

            var httpMethod = new HttpMethod(method);
            client.ApiClient1.SetParameterPosition(httpMethod, pos);
            client.ApiClient1.SetNextResponse("{}", System.Net.HttpStatusCode.OK);

            var result = await client.ApiClient1.GetResponseAsync<TestObject>(httpMethod, new Parameters(new ParameterSerializationSettings())
            {
                { "TestParam1", "Value1" },
                { "TestParam2", 2 },
            });

            // assert
            Assert.That(result.RequestMethod == new HttpMethod(method));
            Assert.That(result.RequestBody?.Contains("TestParam1") == true == (pos == HttpMethodParameterPosition.InBody));
            Assert.That((result.RequestUrl?.ToString().Contains("TestParam1")) == (pos == HttpMethodParameterPosition.InUri));
            Assert.That(result.RequestBody?.Contains("TestParam2") == true == (pos == HttpMethodParameterPosition.InBody));
            Assert.That((result.RequestUrl?.ToString().Contains("TestParam2")) == (pos == HttpMethodParameterPosition.InUri));
        }
    }
}
