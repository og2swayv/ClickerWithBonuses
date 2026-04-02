using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WpfApp2
{
    public class EnemyTemplateConverter : JsonConverter<CEnemyTemplate>
    {
        public override CEnemyTemplate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            JsonDocument jsonDoc = JsonDocument.ParseValue(ref reader);

            try
            {
                string type = jsonDoc.RootElement.GetProperty("$type").GetString();
                string rawJson = jsonDoc.RootElement.GetRawText();

                JsonSerializerOptions localOptions = new JsonSerializerOptions();
                localOptions.PropertyNameCaseInsensitive = true;

                if (type == "CNormalEnemyTemplate")
                {
                    return JsonSerializer.Deserialize<CNormalEnemyTemplate>(rawJson, localOptions);
                }
                else if (type == "CArmoredEnemyTemplate")
                {
                    return JsonSerializer.Deserialize<CArmoredEnemyTemplate>(rawJson, localOptions);
                }
                else if (type == "CShortEnemyTemplate")
                {
                    return JsonSerializer.Deserialize<CShortEnemyTemplate>(rawJson, localOptions);
                }
                else if (type == "CHealerEnemyTemplate")
                {
                    return JsonSerializer.Deserialize<CHealerEnemyTemplate>(rawJson, localOptions);
                }
                else
                {
                    throw new NotSupportedException("Неизвестный тип противника: " + type);
                }
            }
            finally
            {
                jsonDoc.Dispose();
            }
        }

        public override void Write(Utf8JsonWriter writer, CEnemyTemplate value, JsonSerializerOptions options)
        {
            string type = value.GetType().Name;

            JsonSerializerOptions localOptions = new JsonSerializerOptions();
            localOptions.WriteIndented = true;

            string json = JsonSerializer.Serialize(value, value.GetType(), localOptions);
            JsonDocument jsonDoc = JsonDocument.Parse(json);

            try
            {
                writer.WriteStartObject();
                writer.WriteString("$type", type);

                foreach (JsonProperty property in jsonDoc.RootElement.EnumerateObject())
                {
                    property.WriteTo(writer);
                }

                writer.WriteEndObject();
            }
            finally
            {
                jsonDoc.Dispose();
            }
        }
    }
}