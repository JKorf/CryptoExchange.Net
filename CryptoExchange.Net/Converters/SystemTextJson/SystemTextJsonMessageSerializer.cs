using CryptoExchange.Net.Interfaces;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace CryptoExchange.Net.Converters.SystemTextJson
{
    /// <inheritdoc />
    public class SystemTextJsonMessageSerializer : IStringMessageSerializer
    {
        private readonly JsonSerializerOptions _options;

        /// <summary>
        /// ctor
        /// </summary>
        public SystemTextJsonMessageSerializer(JsonSerializerOptions options)
        {
            _options = options;
        }

        /// <inheritdoc />
        public string Serialize<T>(T message) => JsonSerializer.Serialize(message, _options.GetTypeInfo(typeof(T)));
    }
}
