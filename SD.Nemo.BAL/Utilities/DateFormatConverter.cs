// I Priyanshu Singh Cretate This File To Change The Formate of Date In Dto 
// in Any Place You want To Chnages A Formate Of any Column Whose DataType is DateTime 
// then You Please You This Line on the Above column in Dto -----------       [JsonConverter(typeof(DateFormatConverter))]------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Utilities
{
    public class DateFormatConverter : JsonConverter<DateTime?>
    {
        private const string DefaultFormat = "dd/MM/yyyy"; // Set a default format

        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                if (DateTime.TryParseExact(reader.GetString(), DefaultFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
            }
            return null;
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                writer.WriteStringValue(value.Value.ToString(DefaultFormat));
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }
}
