using System.Net.Http.Json;
using System.Text.Json;

namespace CarWash.Wasm.Api;

internal static class ApiExtensions
{
    public static async Task<T> ReadAsync<T>(this HttpClient http, string path, CancellationToken token)
    {
        using var response = await http.GetAsync(path, token);
        return await response.ReadBodyAsync<T>(token);
    }

    public static async Task<T> ReadBodyAsync<T>(this HttpResponseMessage response, CancellationToken token)
    {
        await response.CheckStatusAsync(token);
        return await response.Content.ReadFromJsonAsync<T>(token) ?? throw new JsonException();
    }

    public static async Task CheckStatusAsync(this HttpResponseMessage response, CancellationToken token)
    {
        if (response.IsSuccessStatusCode)
            return;

        string? detail = null;
        if (response.Content.Headers.ContentType?.MediaType == "application/problem+json")
        {
            var problem = await response.Content.ReadFromJsonAsync<JsonElement>(token);
            if (problem.TryGetProperty("detail", out var message))
                detail = message.GetString();
        }

        detail ??= response.StatusCode == System.Net.HttpStatusCode.BadRequest
            ? "Проверьте значения полей."
            : $"Сервер вернул ошибку {(int)response.StatusCode}.";
        throw new HttpRequestException(detail, null, response.StatusCode);
    }

    public static string? UserMessage(this Exception error) => error switch
    {
        HttpRequestException { StatusCode: not null } => error.Message,
        HttpRequestException => "Нет связи с сервером автомойки. Проверьте запуск API и повторите запрос.",
        TaskCanceledException => "Истекло время ожидания ответа сервера.",
        JsonException => "Не удалось прочитать ответ сервера.",
        _ => null
    };
}
