using System.Text.Json;
using System.Text.Json.Serialization;

namespace ByteArrayAsNumberArrayConverterExample
{
    // <ConverterOnly>
    public class ByteArrayAsNumberArrayConverter : JsonConverter<byte[]>
    {
        public override byte[] Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                return reader.GetBytesFromBase64();
            }

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                var byteList = new List<byte>();
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                {
                    byteList.Add(reader.GetByte());
                }

                return byteList.ToArray();
            }

            throw new JsonException("Expected string or start of array.");
        }

        // Keep the default Base64 string format when serializing.
        public override void Write(
            Utf8JsonWriter writer,
            byte[] value,
            JsonSerializerOptions options)
        {
            writer.WriteBase64StringValue(value);
        }
    }
    // </ConverterOnly>

    public class Program
    {
        public static void Run()
        {
            // <Usage>
            var options = new JsonSerializerOptions
            {
                Converters = { new ByteArrayAsNumberArrayConverter() }
            };

            byte[] fromNumberArray = JsonSerializer.Deserialize<byte[]>("[1, 2, 3]", options)!;
            byte[] fromBase64 = JsonSerializer.Deserialize<byte[]>("\"AQID\"", options)!;
            string serialized = JsonSerializer.Serialize(fromNumberArray, options);

            Console.WriteLine($"From number array: [{string.Join(", ", fromNumberArray)}]");
            Console.WriteLine($"From Base64 string: [{string.Join(", ", fromBase64)}]");
            Console.WriteLine($"Serialized: {serialized}");
            // </Usage>
        }
    }
}
