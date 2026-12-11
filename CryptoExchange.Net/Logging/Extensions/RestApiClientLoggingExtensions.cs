using CryptoExchange.Net.Objects;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Net.Http;

namespace CryptoExchange.Net.Logging.Extensions
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public static class RestApiClientLoggingExtensions
    {
        private static readonly Action<ILogger, int?, int?, long, string?, string?, Exception?> _restApiErrorReceived;
        private static readonly Action<ILogger, int?, int?, long, string?, Exception?> _restApiErrorReceivedSensitive;
        private static readonly Action<ILogger, int?, int?, long, string?, Exception?> _restApiResponseReceived;
        private static readonly Action<ILogger, int?, int?, long, Exception?> _restApiResponseReceivedSensitive;
        private static readonly Action<ILogger, int, string, Exception?> _restApiFailedToSyncTime;
        private static readonly Action<ILogger, int, string, Exception?> _restApiNoApiCredentials;
        private static readonly Action<ILogger, int, Uri, Exception?> _restApiCreatingRequest;
        private static readonly Action<ILogger, int, HttpMethod, string, Uri, string, Exception?> _restApiSendingRequest;
        private static readonly Action<ILogger, int, DateTime, Exception?> _restApiRateLimitRetry;
        private static readonly Action<ILogger, int, DateTime, Exception?> _restApiRateLimitPauseUntil;
        private static readonly Action<ILogger, int, RequestDefinition, string?, string, string, Exception?> _restApiSendRequest;
        private static readonly Action<ILogger, int, RequestDefinition, Exception?> _restApiSendWithoutSensitiveRequest;
        private static readonly Action<ILogger, string, Exception?> _restApiCheckingCache;
        private static readonly Action<ILogger, string, Exception?> _restApiCacheHit;
        private static readonly Action<ILogger, string, Exception?> _restApiCacheNotHit;
        private static readonly Action<ILogger, int?, Exception?> _restApiCancellationRequested;
        private static readonly Action<ILogger, string, string, Exception?> _restApiRequestsJoined;

        static RestApiClientLoggingExtensions()
        {
            _restApiErrorReceived = LoggerMessage.Define<int?, int?, long, string?, string?>(
                LogLevel.Warning,
                new EventId(4000, "RestApiErrorReceived"),
                "[Req {RequestId}] {ResponseStatusCode} - error received in {ResponseTime}ms: {ErrorMessage}, Data: {OriginalData}");

            _restApiErrorReceivedSensitive = LoggerMessage.Define<int?, int?, long, string?>(
                LogLevel.Warning,
                new EventId(4000, "RestApiErrorReceived"),
                "[Req {RequestId}] {ResponseStatusCode} - error received in {ResponseTime}ms: {ErrorMessage}");

            _restApiResponseReceived = LoggerMessage.Define<int?, int?, long, string?>(
                LogLevel.Debug,
                new EventId(4001, "RestApiResponseReceived"),
                "[Req {RequestId}] {ResponseStatusCode} - response received in {ResponseTime}ms: {OriginalData}");

            _restApiResponseReceivedSensitive = LoggerMessage.Define<int?, int?, long>(
                LogLevel.Debug,
                new EventId(4001, "RestApiResponseReceived"),
                "[Req {RequestId}] {ResponseStatusCode} - response received in {ResponseTime}ms");

            _restApiFailedToSyncTime = LoggerMessage.Define<int, string>(
                LogLevel.Debug,
                new EventId(4002, "RestApiFailedToSyncTime"),
                "[Req {RequestId}] failed to sync time, aborting request: {ErrorMessage}");

            _restApiNoApiCredentials = LoggerMessage.Define<int, string>(
                LogLevel.Warning,
                new EventId(4003, "RestApiNoApiCredentials"),
                "[Req {RequestId}] request {RestApiUri} failed because no ApiCredentials were provided");

            _restApiCreatingRequest = LoggerMessage.Define<int, Uri>(
                LogLevel.Information,
                new EventId(4004, "RestApiCreatingRequest"),
                "[Req {RequestId}] creating request for {RestApiUri}");

            _restApiSendingRequest = LoggerMessage.Define<int, HttpMethod, string, Uri, string>(
                LogLevel.Trace,
                new EventId(4005, "RestApiSendingRequest"),
                "[Req {RequestId}] sending {Method} {Signed} request to {RestApiUri}{Query}");

            _restApiRateLimitRetry = LoggerMessage.Define<int, DateTime>(
                LogLevel.Warning,
                new EventId(4006, "RestApiRateLimitRetry"),
                "[Req {RequestId}] received ratelimit error, retrying after {Timestamp}");

            _restApiRateLimitPauseUntil = LoggerMessage.Define<int, DateTime>(
                LogLevel.Warning,
                new EventId(4007, "RestApiRateLimitPauseUntil"),
                "[Req {RequestId}] ratelimit error from server, pausing requests until {Until}");

            _restApiSendRequest = LoggerMessage.Define<int, RequestDefinition, string?, string, string>(
                LogLevel.Debug,
                new EventId(4008, "RestApiSendRequest"),
                "[Req {RequestId}] sending {Definition} request with body {Body}, query parameters {Query} and headers {Headers}");

            _restApiSendWithoutSensitiveRequest = LoggerMessage.Define<int, RequestDefinition>(
                LogLevel.Debug,
                new EventId(4008, "RestApiSendRequest"),
                "[Req {RequestId}] sending {Definition} request");

            _restApiCheckingCache = LoggerMessage.Define<string>(
                LogLevel.Trace,
                new EventId(4009, "RestApiCheckingCache"),
                "checking cache for key {Key}");

            _restApiCacheHit = LoggerMessage.Define<string>(
                LogLevel.Trace,
                new EventId(4010, "RestApiCacheHit"),
                "cache hit for key {Key}");

            _restApiCacheNotHit = LoggerMessage.Define<string>(
                LogLevel.Trace,
                new EventId(4011, "RestApiCacheNotHit"),
                "cache not hit for key {Key}");

            _restApiCancellationRequested = LoggerMessage.Define<int?>(
                LogLevel.Debug,
                new EventId(4012, "RestApiCancellationRequested"),
                "[Req {RequestId}] request cancelled by user");

            _restApiRequestsJoined = LoggerMessage.Define<string, string>(
                LogLevel.Debug,
                new EventId(4013, "RestApiRequestsJoined"),
                "Request for {Method} {Path} joined with in flight request");
        }

        public static void RestApiErrorReceived(this ILogger logger, int? requestId, HttpStatusCode? responseStatusCode, long responseTime, string? error, string? originalData, Exception? exception)
        {
            _restApiErrorReceived(logger, requestId, (int?)responseStatusCode, responseTime, error, originalData, exception);
        }

        public static void RestApiErrorReceived(this ILogger logger, int? requestId, HttpStatusCode? responseStatusCode, long responseTime, string? error, Exception? exception)
        {
            _restApiErrorReceivedSensitive(logger, requestId, (int?)responseStatusCode, responseTime, error, exception);
        }

        public static void RestApiResponseReceived(this ILogger logger, int? requestId, HttpStatusCode? responseStatusCode, long responseTime)
        {
            _restApiResponseReceivedSensitive(logger, requestId, (int?)responseStatusCode, responseTime, null);
        }

        public static void RestApiResponseReceived(this ILogger logger, int? requestId, HttpStatusCode? responseStatusCode, long responseTime, string? originalData)
        {
            _restApiResponseReceived(logger, requestId, (int?)responseStatusCode, responseTime, originalData, null);
        }

        public static void RestApiFailedToSyncTime(this ILogger logger, int requestId, string error)
        {
            _restApiFailedToSyncTime(logger, requestId, error, null);
        }

        public static void RestApiNoApiCredentials(this ILogger logger, int requestId, string uri)
        {
            _restApiNoApiCredentials(logger, requestId, uri, null);
        }

        public static void RestApiCreatingRequest(this ILogger logger, int requestId, Uri uri)
        {
            _restApiCreatingRequest(logger, requestId, uri, null);
        }

        public static void RestApiSendingRequest(this ILogger logger, int requestId, HttpMethod method, string signed, Uri uri, string paramString)
        {
            _restApiSendingRequest(logger, requestId, method, signed, uri, paramString, null);
        }

        public static void RestApiRateLimitRetry(this ILogger logger, int requestId, DateTime retryAfter)
        {
            _restApiRateLimitRetry(logger, requestId, retryAfter, null);
        }

        public static void RestApiRateLimitPauseUntil(this ILogger logger, int requestId, DateTime retryAfter)
        {
            _restApiRateLimitPauseUntil(logger, requestId, retryAfter, null);
        }

        public static void RestApiSendRequest(this ILogger logger, int requestId, RequestDefinition definition, string? body, string query, string headers)
        {
            _restApiSendRequest(logger, requestId, definition, body, query, headers, null);
        }

        public static void RestApiSendRequest(this ILogger logger, int requestId, RequestDefinition definition)
        {
            _restApiSendWithoutSensitiveRequest(logger, requestId, definition, null);
        }

        public static void CheckingCache(this ILogger logger, string key)
        {
            _restApiCheckingCache(logger, key, null);
        }

        public static void CacheHit(this ILogger logger, string key)
        {
            _restApiCacheHit(logger, key, null);
        }

        public static void CacheNotHit(this ILogger logger, string key)
        {
            _restApiCacheNotHit(logger, key, null);
        }

        public static void RestApiCancellationRequested(this ILogger logger, int? requestId)
        {
            _restApiCancellationRequested(logger, requestId, null);
        }

        public static void RestApiRequestsJoined(this ILogger logger, string method, string path)
        {
            _restApiRequestsJoined(logger, method, path, null);
        }
    }
}
