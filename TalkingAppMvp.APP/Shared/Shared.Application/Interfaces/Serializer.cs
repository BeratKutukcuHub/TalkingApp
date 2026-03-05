using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TalkingAppMvp.App.Shared.Application.Interfaces
{
    public static class Serializer
    {
        private readonly static JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
        };
        public static T? Deserialize<T>(string obj)
        => JsonSerializer.Deserialize<T>(obj, _options);

        public static string Serialize<T>(T obj)
        => JsonSerializer.Serialize<T>(obj, _options);
    }
}