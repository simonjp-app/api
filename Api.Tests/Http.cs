using System.Text;
using System.Text.Json;

namespace Api.Tests;

internal static class Http
{
    public static StringContent Json(string payload)
    {
        return new StringContent(payload, Encoding.UTF8, "application/json");
    }

    public static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(content);
        return document.RootElement.Clone();
    }

    public static Guid UuidFrom(Uri location)
    {
        return Guid.Parse(location.Segments[^1]);
    }
}
