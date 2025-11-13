using System.Text.Json;

namespace Infrastructure.Common;

public sealed class JsonReader
{
    public static JsonElement? SelectToken(JsonElement root, string path)
    {
        var parts = path.Split('.');

        JsonElement current = root;
        if (parts.Any(part => current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(part, out current)))
        {
            return null;
        }

        return current;
    }
}
