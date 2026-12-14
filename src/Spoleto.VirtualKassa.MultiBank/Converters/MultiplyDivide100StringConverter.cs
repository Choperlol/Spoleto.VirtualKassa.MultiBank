using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Spoleto.VirtualKassa.MultiBank.Converters
{
    public class MultiplyDivide100StringConverter : JsonConverter<string?>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var str = reader.GetString();
                var parsed = decimal.TryParse(str, CultureInfo.InvariantCulture, out var result);

                if (!parsed)
                {
                    return str;
                }

                return (result / 100M).ToString();
            }

            var value = reader.GetDecimal();
            return (value / 100M).ToString();
        }

        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
        {
            var parsed = decimal.TryParse(value, out var result);

            if (parsed)
            {
                writer.WriteStringValue((result * 100M).ToString());
            }
            else
            {
                writer.WriteStringValue(value);
            }
        }
    }
}
