using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

// ReSharper disable UnusedType.Global

namespace KmyTarkovUtils
{
    /// <summary>
    ///     Writes a dictionary as an array of [key, value] pairs, for keys that can't be a JSON property name
    /// </summary>
    /// <remarks>
    ///     For System.Text.Json, the game's Newtonsoft.Json is an IL2CPP library on SPT 5.0 and can't handle .NET objects
    /// </remarks>
    public class CustomDictionaryConverter<TKey, TValue> : JsonConverter<IDictionary<TKey, TValue>>
    {
        public override void Write(Utf8JsonWriter writer, IDictionary<TKey, TValue> value,
            JsonSerializerOptions options)
        {
            writer.WriteStartArray();

            foreach (var kvp in value)
            {
                writer.WriteStartArray();

                JsonSerializer.Serialize(writer, kvp.Key, options);
                JsonSerializer.Serialize(writer, kvp.Value, options);

                writer.WriteEndArray();
            }

            writer.WriteEndArray();
        }

        public override IDictionary<TKey, TValue> Read(ref Utf8JsonReader reader, Type typeToConvert,
            JsonSerializerOptions options)
        {
            Expect(ref reader, JsonTokenType.StartArray);

            var dictionary = new Dictionary<TKey, TValue>();

            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            {
                Expect(ref reader, JsonTokenType.StartArray);

                reader.Read();
                var key = JsonSerializer.Deserialize<TKey>(ref reader, options);

                reader.Read();
                var value = JsonSerializer.Deserialize<TValue>(ref reader, options);

                reader.Read();
                Expect(ref reader, JsonTokenType.EndArray);

                dictionary.Add(key!, value);
            }

            return dictionary;
        }

        private static void Expect(ref Utf8JsonReader reader, JsonTokenType tokenType)
        {
            if (reader.TokenType != tokenType)
            {
                throw new JsonException(
                    $"Expected {tokenType} but got {reader.TokenType}, can't converter to IDictionary<{typeof(TKey)}, {typeof(TValue)}>");
            }
        }

        public override bool CanConvert(Type typeToConvert)
        {
            return typeof(IDictionary<TKey, TValue>).IsAssignableFrom(typeToConvert) &&
                   typeToConvert.IsAssignableFrom(typeof(Dictionary<TKey, TValue>));
        }
    }
}
