using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects.Options;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoExchange.Net.Clients
{
    /// <summary>
    /// Base API for all API clients
    /// </summary>
    public abstract class BaseApiClient : IDisposable, IBaseApiClient
    {
        private const string _maskString = "[****]";

        /// <summary>
        /// Client name
        /// </summary>
        protected string? _clientName;

        /// <summary>
        /// Logger
        /// </summary>
        protected ILogger _logger;

        /// <summary>
        /// If we are disposing
        /// </summary>
        protected bool _disposed;

        /// <summary>
        /// Whether a proxy is configured
        /// </summary>
        protected bool _proxyConfigured;

        /// <summary>
        /// Name of the client
        /// </summary>
        protected internal string ClientName
        {
            get
            {
                if (_clientName != null)
                    return _clientName;

                _clientName = GetType().Name;
                return _clientName;
            }
        }

        /// <summary>
        /// The name of the exchange this client is for
        /// </summary>
        public string Exchange { get; }

        /// <summary>
        /// The environment this client communicates to
        /// </summary>
        public string BaseAddress { get; }

        /// <summary>
        /// Output the original string data along with the deserialized object
        /// </summary>
        public bool OutputOriginalData { get; }

        /// <summary>
        /// Api options
        /// </summary>
        public ApiOptions ApiOptions { get; }

        /// <summary>
        /// Client Options
        /// </summary>
        public ExchangeOptions ClientOptions { get; }

        /// <summary>
        /// Mapping of a response code to known error types
        /// </summary>
        protected internal virtual ErrorMapping ErrorMapping { get; } = new ErrorMapping([]);

        /// <summary>
        /// Current rate limit admission override
        /// </summary>
        protected readonly AsyncLocal<RateLimitAdmission?> AdmissionOverride = new();

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="loggerFactory">Logger factory</param>
        /// <param name="exchange">The exchange name</param>
        /// <param name="outputOriginalData">Should data from this client include the original data in the call result</param>
        /// <param name="baseAddress">Base address for this API client</param>
        /// <param name="clientOptions">Client options</param>
        /// <param name="apiOptions">Api options</param>
        protected BaseApiClient(
            ILoggerFactory? loggerFactory,
            string exchange,
            bool outputOriginalData,
            string baseAddress,
            ExchangeOptions clientOptions,
            ApiOptions apiOptions)
        {
            var loggerName = ClientName.StartsWith(exchange, StringComparison.OrdinalIgnoreCase)
                 ? exchange + "." + ClientName.Substring(exchange.Length).TrimStart('.')
                 : exchange + "." + ClientName;
            _logger = loggerFactory?.CreateLogger(loggerName) ?? NullLogger.Instance;

            Exchange = exchange;
            ClientOptions = clientOptions;
            ApiOptions = apiOptions;
            OutputOriginalData = outputOriginalData;
            BaseAddress = baseAddress;

            _proxyConfigured = ClientOptions.Proxy != null;
        }

        /// <inheritdoc />
        public abstract string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null);

        /// <summary>
        /// Get error info for a response code
        /// </summary>
        public ErrorInfo GetErrorInfo(int code, string? message = null) => GetErrorInfo(code.ToString(), message);

        /// <summary>
        /// Get error info for a response code
        /// </summary>
        public ErrorInfo GetErrorInfo(string code, string? message = null) => ErrorMapping.GetErrorInfo(code.ToString(), message);

        /// <summary>
        /// Mask the string value if LogSensitiveData is not enabled
        /// </summary>
        [return: NotNullIfNotNull(nameof(value))]
        protected internal string? MaskIfSensitiveLoggingDisabled(string? value) => value == null ? null : ClientOptions.LogSensitiveData ? value : _maskString;

        /// <inheritdoc />
        public async Task<TResult> WithRateLimitAdmissionAsync<TResult>(
            RateLimitAdmission admission,
            Func<Task<TResult>> operation)
        {
            if (admission == null)
                throw new ArgumentNullException(nameof(admission));
            if (operation == null)
                throw new ArgumentNullException(nameof(operation));

            var previous = AdmissionOverride.Value;
            AdmissionOverride.Value = admission;

            try
            {
                return await operation().ConfigureAwait(false);
            }
            finally
            {
                AdmissionOverride.Value = previous;
            }
        }

        /// <summary>
        /// Dispose
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Dispose
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            _disposed = true;
        }
    }
}
