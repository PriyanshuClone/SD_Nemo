using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SD.Nemo.BAL.Utilities
{
    /// <summary>
    /// Custom JSON converter for nullable Guid that handles empty strings and null values.
    /// Converts empty strings to null for Guid? properties.
    /// </summary>
    public class NullableGuidConverter : JsonConverter<Guid?>
    {
        public override Guid? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                var stringValue = reader.GetString();
                
                // Handle empty string or whitespace as null
                if (string.IsNullOrWhiteSpace(stringValue))
                {
                    return null;
                }

                // Try to parse as Guid
                if (Guid.TryParse(stringValue, out Guid guidValue))
                {
                    return guidValue;
                }

                // If parsing fails, return null instead of throwing
                return null;
            }

            // For other token types, return null
            return null;
        }

        public override void Write(Utf8JsonWriter writer, Guid? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                writer.WriteStringValue(value.Value.ToString());
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }
}

