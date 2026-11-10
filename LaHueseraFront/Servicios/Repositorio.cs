using System.Text;
using System.Text.Json;

namespace LaHueseraFront.Servicios;

public class Repositorio : IRepositorio
{
    private readonly HttpClient _httpClient;
    private const string FallbackBaseUrl = "https://lahuesera-api-itm-atgudrdvdsbhgzct.brazilsouth-01.azurewebsites.net/";

    private JsonSerializerOptions _jsonDefaultOptions => new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public Repositorio(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private async Task<HttpResponseMessage> SendWithFallbackAsync(Func<string, Task<HttpResponseMessage>> action, string relativeUrl)
    {
        var cleanUrl = relativeUrl.TrimStart('/');
        try
        {
            return await action(cleanUrl);
        }
        catch
        {
            return await action($"{FallbackBaseUrl}{cleanUrl}");
        }
    }

    public async Task<object> DeleteAsync(string url)
    {
        var response = await SendWithFallbackAsync(u => _httpClient.DeleteAsync(u), url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<T> GetAsync<T>(string url)
    {
        var response = await SendWithFallbackAsync(u => _httpClient.GetAsync(u), url);
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(content, _jsonDefaultOptions)!;
    }

    public async Task<T> GetByIdAsync<T>(string url, int id)
    {
        var requestUrl = $"{url}/{id}";
        var response = await SendWithFallbackAsync(u => _httpClient.GetAsync(u), requestUrl);
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(content, _jsonDefaultOptions)!;
    }

    public async Task<object> PostAsync<T>(string url, T model)
    {
        var response = await SendWithFallbackAsync(u =>
        {
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            return _httpClient.PostAsync(u, content);
        }, url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<TResponse?> PostAndReadAsync<TRequest, TResponse>(string url, TRequest model)
    {
        var response = await SendWithFallbackAsync(u =>
        {
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            return _httpClient.PostAsync(u, content);
        }, url);

        if (!response.IsSuccessStatusCode)
        {
            return default;
        }
        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TResponse>(responseContent, _jsonDefaultOptions);
    }

    public async Task<object> PutAsync<T>(string url, T model)
    {
        var response = await SendWithFallbackAsync(u =>
        {
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            return _httpClient.PutAsync(u, content);
        }, url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }
}
