using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace CryptoExchange.Net.Converters.SystemTextJson
{
    /// <summary>
    /// Converter for parsing object or array responses
    /// </summary>
    public class ObjectOrArrayConverter : JsonConverterFactory
    {
        /// <inheritdoc />
        public override bool CanConvert(Type typeToConvert) => !typeToConvert.IsValueType;
        /// <inheritdoc />
#if NET8_0
[UnconditionalSuppressMessage("AOT", "IL3050",
    Justification = "Generic type is constrained to reference types, " +
        "which is recognized by the AOT analyzer from .NET 9 onwards.")]
#endif
        public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var type = typeof(InternalObjectOrArrayConverter<>).MakeGenericType(typeToConvert);
            return (JsonConverter)Activator.CreateInstance(type)!;
        }

        private class InternalObjectOrArrayConverter<T> : JsonConverter<T>
            where T : class
        {
            public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.StartObject && !typeToConvert.IsArray)
                {
                    // Object to object
                    return JsonDocument.ParseValue(ref reader).Deserialize<T>((JsonTypeInfo<T>)options.GetTypeInfo(typeof(T)));
                }
                else if (reader.TokenType == JsonTokenType.StartArray && typeToConvert.IsArray)
                {
                    // Array to array
                    return JsonDocument.ParseValue(ref reader).Deserialize<T>((JsonTypeInfo<T>)options.GetTypeInfo(typeof(T)));
                }
                else if (reader.TokenType == JsonTokenType.StartArray)
                {
                    // Array to object
                    JsonDocument.ParseValue(ref reader).Deserialize<T[]>((JsonTypeInfo<T[]>)options.GetTypeInfo(typeof(T[])));
                    return default;
                }
                else
                {
                    // Object to array
                    JsonDocument.ParseValue(ref reader);
                    return default;
                }
            }

            public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
            {
                JsonSerializer.Serialize(writer, value, (JsonTypeInfo<T>)options.GetTypeInfo(typeof(T)));
            }
        }
    }
}
