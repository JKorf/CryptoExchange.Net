using CryptoExchange.Net.RateLimiting.Interfaces;
using System.Collections.Concurrent;
using System.Net.Http;

namespace CryptoExchange.Net.Objects
{
    /// <summary>
    /// Request definitions cache
    /// </summary>
    public class RequestDefinitionCache
    {
        private const int _maxDefinitions = 256;
        private volatile int _count;
        private readonly ConcurrentDictionary<string, RequestDefinition> _definitions = new();

        /// <summary>
        /// Get a definition if it is already in the cache or create a new definition and add it to the cache
        /// </summary>
        /// <param name="method">The HttpMethod</param>
        /// <param name="baseAddress">The base address/host</param>
        /// <param name="path">Endpoint path</param>
        /// <param name="authenticated">Endpoint is authenticated</param>
        /// <returns></returns>
        public RequestDefinition GetOrCreate(HttpMethod method, string baseAddress, string path, bool authenticated)
            => GetOrCreate(method, baseAddress, path, authenticated, true);

        /// <summary>
        /// Get or create a request definition. Set <paramref name="cacheDefinition"/> to false
        /// for dynamic paths to bypass both cache lookup and storage.
        /// </summary>
        public RequestDefinition GetOrCreate(HttpMethod method, string baseAddress, string path, bool authenticated = false, bool cacheDefinition = true)
            => GetOrCreate(method, baseAddress, path, null, 0, authenticated, cacheDefinition: cacheDefinition);

        /// <summary>
        /// Get a definition if it is already in the cache or create a new definition and add it to the cache
        /// </summary>
        /// <param name="method">The HttpMethod</param>
        /// <param name="baseAddress">The base address/host</param>
        /// <param name="path">Endpoint path</param>
        /// <param name="rateLimitGate">The rate limit gate</param>
        /// <param name="weight">Request weight</param>
        /// <param name="authenticated">Endpoint is authenticated</param>
        /// <returns></returns>
        public RequestDefinition GetOrCreate(HttpMethod method, string baseAddress, string path, IRateLimitGate rateLimitGate, int weight, bool authenticated)
            => GetOrCreate(method, baseAddress, path, rateLimitGate, weight, authenticated, cacheDefinition: true);

        /// <summary>
        /// Get a definition if it is already in the cache or create a new definition and add it to the cache
        /// </summary>
        /// <param name="baseAddress">The base address/host</param>
        /// <param name="method">The HttpMethod</param>
        /// <param name="path">Endpoint path</param>
        /// <param name="rateLimitGate">The rate limit gate</param>
        /// <param name="limitGuard">The rate limit guard for this specific endpoint</param>
        /// <param name="weight">Request weight</param>
        /// <param name="authenticated">Endpoint is authenticated</param>
        /// <param name="requestBodyFormat">Request body format</param>
        /// <param name="parameterPosition">Parameter position</param>
        /// <param name="arraySerialization">Array serialization type</param>
        /// <param name="preventCaching">Prevent request caching</param>
        /// <param name="tryParseOnNonSuccess">Try parse the response even when status is not success</param>
        /// <param name="forcePathEndWithSlash">Force trailing `/`</param>
        /// <param name="identifier">Optional request identifier override</param>
        /// <param name="preventRequestCoalescing">Whether concurrent identical requests should be prevented from sharing the same request/response</param>
        /// <returns></returns>
        public RequestDefinition GetOrCreate(
            HttpMethod method,
            string baseAddress,
            string path,
            IRateLimitGate? rateLimitGate,
            int weight,
            bool authenticated,
            IRateLimitGuard? limitGuard,
            RequestBodyFormat? requestBodyFormat,
            HttpMethodParameterPosition? parameterPosition,
            ArrayParametersSerialization? arraySerialization,
            bool? preventCaching,
            bool? tryParseOnNonSuccess,
            bool? forcePathEndWithSlash,
            string? identifier,
            bool? preventRequestCoalescing)
            => GetOrCreate(method, baseAddress, path, rateLimitGate, weight, authenticated, false, limitGuard,
                requestBodyFormat, parameterPosition, arraySerialization, preventCaching, tryParseOnNonSuccess,
                forcePathEndWithSlash, identifier, preventRequestCoalescing, true);

        /// <summary>
        /// Get a definition if it is already in the cache or create a new definition and add it to the cache
        /// </summary>
        /// <param name="baseAddress">The base address/host</param>
        /// <param name="method">The HttpMethod</param>
        /// <param name="path">Endpoint path</param>
        /// <param name="rateLimitGate">The rate limit gate</param>
        /// <param name="limitGuard">The rate limit guard for this specific endpoint</param>
        /// <param name="weight">Request weight</param>
        /// <param name="authenticated">Endpoint is authenticated</param>
        /// <param name="requestBodyFormat">Request body format</param>
        /// <param name="parameterPosition">Parameter position</param>
        /// <param name="arraySerialization">Array serialization type</param>
        /// <param name="preventCaching">Prevent request caching</param>
        /// <param name="tryParseOnNonSuccess">Try parse the response even when status is not success</param>
        /// <param name="forcePathEndWithSlash">Force trailing `/`</param>
        /// <param name="identifier">Optional request identifier override</param>
        /// <param name="preventRequestCoalescing">Whether concurrent identical requests should be prevented from sharing the same request/response</param>
        /// <param name="allowEmptyResponse">Return default data for a successful response with an empty body</param>
        /// <returns></returns>
        public RequestDefinition GetOrCreate(
            HttpMethod method,
            string baseAddress,
            string path,
            IRateLimitGate? rateLimitGate,
            int weight,
            bool authenticated,
            bool allowEmptyResponse,
            IRateLimitGuard? limitGuard,
            RequestBodyFormat? requestBodyFormat,
            HttpMethodParameterPosition? parameterPosition,
            ArrayParametersSerialization? arraySerialization,
            bool? preventCaching,
            bool? tryParseOnNonSuccess,
            bool? forcePathEndWithSlash,
            string? identifier,
            bool? preventRequestCoalescing)
            => GetOrCreate(method, baseAddress, path, rateLimitGate, weight, authenticated, allowEmptyResponse, limitGuard,
                requestBodyFormat, parameterPosition, arraySerialization, preventCaching, tryParseOnNonSuccess,
                forcePathEndWithSlash, identifier, preventRequestCoalescing, true);

        /// <summary>
        /// Get a definition if it is already in the cache or create a new definition and add it to the cache
        /// </summary>
        /// <param name="baseAddress">The base address/host</param>
        /// <param name="method">The HttpMethod</param>
        /// <param name="path">Endpoint path</param>
        /// <param name="rateLimitGate">The rate limit gate</param>
        /// <param name="limitGuard">The rate limit guard for this specific endpoint</param>
        /// <param name="weight">Request weight</param>
        /// <param name="authenticated">Endpoint is authenticated</param>
        /// <param name="requestBodyFormat">Request body format</param>
        /// <param name="parameterPosition">Parameter position</param>
        /// <param name="arraySerialization">Array serialization type</param>
        /// <param name="preventCaching">Prevent request caching</param>
        /// <param name="tryParseOnNonSuccess">Try parse the response even when status is not success</param>
        /// <param name="forcePathEndWithSlash">Force trailing `/`</param>
        /// <param name="identifier">Optional request identifier override</param>
        /// <param name="preventRequestCoalescing">Whether concurrent identical requests should be prevented from sharing the same request/response</param>
        /// <param name="cacheDefinition">Set to false for dynamic paths to bypass definition lookup and storage. Independent of response caching.</param>
        public RequestDefinition GetOrCreate(
            HttpMethod method,
            string baseAddress,
            string path,
            IRateLimitGate? rateLimitGate,
            int weight = 1,
            bool authenticated = false,
            IRateLimitGuard? limitGuard = null,
            RequestBodyFormat? requestBodyFormat = null,
            HttpMethodParameterPosition? parameterPosition = null,
            ArrayParametersSerialization? arraySerialization = null,
            bool? preventCaching = null,
            bool? tryParseOnNonSuccess = null,
            bool? forcePathEndWithSlash = null,
            string? identifier = null,
            bool? preventRequestCoalescing = null,
            bool cacheDefinition = true)
            => GetOrCreate(method, baseAddress, path, rateLimitGate, weight, authenticated, false, limitGuard,
                requestBodyFormat, parameterPosition, arraySerialization, preventCaching, tryParseOnNonSuccess,
                forcePathEndWithSlash, identifier, preventRequestCoalescing, cacheDefinition);

        /// <summary>
        /// Get a definition if it is already in the cache or create a new definition and add it to the cache
        /// </summary>
        /// <param name="baseAddress">The base address/host</param>
        /// <param name="method">The HttpMethod</param>
        /// <param name="path">Endpoint path</param>
        /// <param name="rateLimitGate">The rate limit gate</param>
        /// <param name="limitGuard">The rate limit guard for this specific endpoint</param>
        /// <param name="weight">Request weight</param>
        /// <param name="authenticated">Endpoint is authenticated</param>
        /// <param name="requestBodyFormat">Request body format</param>
        /// <param name="parameterPosition">Parameter position</param>
        /// <param name="arraySerialization">Array serialization type</param>
        /// <param name="preventCaching">Prevent request caching</param>
        /// <param name="tryParseOnNonSuccess">Try parse the response even when status is not success</param>
        /// <param name="forcePathEndWithSlash">Force trailing `/`</param>
        /// <param name="identifier">Optional request identifier override</param>
        /// <param name="preventRequestCoalescing">Whether concurrent identical requests should be prevented from sharing the same request/response</param>
        /// <param name="allowEmptyResponse">Return default data for a successful response with an empty body</param>
        /// <param name="cacheDefinition">Set to false for dynamic paths to bypass definition lookup and storage. Independent of response caching.</param>
        public RequestDefinition GetOrCreate(
            HttpMethod method,
            string baseAddress,
            string path,
            IRateLimitGate? rateLimitGate,
            int weight,
            bool authenticated,
            bool allowEmptyResponse,
            IRateLimitGuard? limitGuard = null,
            RequestBodyFormat? requestBodyFormat = null,
            HttpMethodParameterPosition? parameterPosition = null,
            ArrayParametersSerialization? arraySerialization = null,
            bool? preventCaching = null,
            bool? tryParseOnNonSuccess = null,
            bool? forcePathEndWithSlash = null,
            string? identifier = null,
            bool? preventRequestCoalescing = null,
            bool cacheDefinition = true)
        {
            string? key = null;
            if (cacheDefinition)
            {
                key = identifier ?? $"{path}{method.Method}{baseAddress}";
                if (_definitions.TryGetValue(key, out var cached))
                    return cached;
            }

            var def = new RequestDefinition(baseAddress, path, method)
            {
                Authenticated = authenticated,
                AllowEmptyResponse = allowEmptyResponse,
                LimitGuard = limitGuard,
                RateLimitGate = rateLimitGate,
                Weight = weight,
                ArraySerialization = arraySerialization,
                RequestBodyFormat = requestBodyFormat,
                ParameterPosition = parameterPosition,
                PreventCaching = preventCaching ?? false,
                TryParseOnNonSuccess = tryParseOnNonSuccess ?? false,
                ForcePathEndWithSlash = forcePathEndWithSlash ?? false,
                PreventRequestCoalescing = preventRequestCoalescing ?? false,
            };

            if (key == null || _count >= _maxDefinitions)
                return def;

            lock (_definitions)
            {
                if (_count < _maxDefinitions && _definitions.TryAdd(key, def))
                    _count++;
            }

            return def;
        }
    }
}
