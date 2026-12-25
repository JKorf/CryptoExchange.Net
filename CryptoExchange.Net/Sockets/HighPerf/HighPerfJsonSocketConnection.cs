using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Exceptions;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets.Default.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoExchange.Net.Sockets.HighPerf
{
    /// <summary>
    /// A single socket connection focused on performance expecting JSON data
    /// </summary>
    /// <typeparam name="T">The type of updates this connection produces</typeparam>
    public class HighPerfJsonSocketConnection<T> : HighPerfSocketConnection<T>
    {
        private JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// ctor
        /// </summary>
        public HighPerfJsonSocketConnection(
            ILogger logger,
            IWebsocketFactory socketFactory,
            WebSocketParameters parameters,
            SocketApiClient apiClient,
            JsonSerializerOptions serializerOptions)
            : base(logger, socketFactory, parameters, apiClient)
        {
            _jsonOptions = serializerOptions;
        }

        /// <inheritdoc />
        protected override async Task ProcessAsync(CancellationToken ct)
        {
            try
            {
                var typeInfo = (JsonTypeInfo<T>)_jsonOptions.GetTypeInfo(typeof(T));
                await foreach (var update in JsonSerializer.DeserializeAsyncEnumerable<T>(_pipe.Reader, typeInfo, true, ct).ConfigureAwait(false))
                {
                    foreach (var sub in _typedSubscriptions)
                        DelegateToSubscription(_typedSubscriptions[0], update!);
                }
            }
            catch (OperationCanceledException) { }
        }

    }
}
