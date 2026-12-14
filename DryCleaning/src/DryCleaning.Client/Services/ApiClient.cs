using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace DryCleaning.Client.Services;

/// <summary>
/// Отправляет запросы к API химчистки и превращает ошибки в <see cref="ApiException"/> с понятным текстом
/// </summary>
/// <param name="httpClient">HTTP-клиент с адресом API</param>
public class ApiClient(HttpClient httpClient)
{
    private readonly HttpClient _httpClient = httpClient;

    /// <summary>
    /// Получает данные
    /// </summary>
    /// <typeparam name="T">Тип данных в ответе</typeparam>
    /// <param name="path">Путь относительно адреса API</param>
    /// <returns>Данные из ответа</returns>
    /// <exception cref="ApiException">Сервер недоступен, вернул ошибку или неожиданный ответ</exception>
    public async Task<T> GetAsync<T>(string path)
    {
        using var response = await SendAsync(HttpMethod.Get, path);

        try
        {
            return await response.Content.ReadFromJsonAsync<T>()
                ?? throw new ApiException("Сервер вернул пустой ответ.", response.StatusCode);
        }
        catch (JsonException exception)
        {
            throw new ApiException("Не удалось прочитать ответ сервера.", response.StatusCode, exception);
        }
    }

    /// <summary>
    /// Создаёт запись
    /// </summary>
    /// <typeparam name="T">Тип данных запроса</typeparam>
    /// <param name="path">Путь относительно адреса API</param>
    /// <param name="data">Данные новой записи</param>
    /// <exception cref="ApiException">Сервер недоступен или вернул ошибку</exception>
    public async Task PostAsync<T>(string path, T data)
    {
        using var response = await SendAsync(HttpMethod.Post, path, JsonContent.Create(data));
    }

    /// <summary>
    /// Изменяет запись
    /// </summary>
    /// <typeparam name="T">Тип данных запроса</typeparam>
    /// <param name="path">Путь относительно адреса API</param>
    /// <param name="data">Новые данные записи</param>
    /// <exception cref="ApiException">Сервер недоступен или вернул ошибку</exception>
    public async Task PutAsync<T>(string path, T data)
    {
        using var response = await SendAsync(HttpMethod.Put, path, JsonContent.Create(data));
    }

    /// <summary>
    /// Удаляет запись
    /// </summary>
    /// <param name="path">Путь относительно адреса API</param>
    /// <exception cref="ApiException">Сервер недоступен или вернул ошибку</exception>
    public async Task DeleteAsync(string path)
    {
        using var response = await SendAsync(HttpMethod.Delete, path);
    }

    /// <summary>
    /// Отправляет запрос и проверяет, что он выполнен успешно
    /// </summary>
    /// <param name="method">Метод HTTP</param>
    /// <param name="path">Путь относительно адреса API</param>
    /// <param name="content">Тело запроса</param>
    /// <returns>Успешный ответ</returns>
    /// <exception cref="ApiException">Сервер недоступен или вернул ошибку</exception>
    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, HttpContent? content = null)
    {
        using var request = new HttpRequestMessage(method, path) { Content = content };

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request);
        }
        catch (HttpRequestException exception)
        {
            throw new ApiException("Не удалось связаться с сервером. Проверьте, что API запущен, и повторите попытку.",
                innerException: exception);
        }
        catch (OperationCanceledException exception)
        {
            throw new ApiException("Сервер не ответил вовремя. Повторите попытку.", innerException: exception);
        }

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        using (response)
        {
            throw new ApiException(await ReadErrorAsync(response), response.StatusCode);
        }
    }

    /// <summary>
    /// Составляет сообщение об ошибке по ответу API
    /// </summary>
    /// <param name="response">Ответ с кодом ошибки</param>
    /// <returns>Сообщение для пользователя</returns>
    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return "Запись не найдена.";
        }

        var defaultMessage = $"Сервер вернул ошибку (код {(int)response.StatusCode}).";

        ApiProblem? problem;
        try
        {
            problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
        }
        catch (JsonException)
        {
            // В теле ответа не ProblemDetails — показываем только код ошибки
            return defaultMessage;
        }

        // У ошибок проверки данных общий заголовок на английском, поэтому показываем только сообщения по полям
        if (problem?.Errors is { Count: > 0 } errors)
        {
            return string.Join(" ", errors.Values.SelectMany(messages => messages).Distinct());
        }

        var message = string.Join(" ", new[] { problem?.Title, problem?.Detail }
            .Where(text => !string.IsNullOrWhiteSpace(text)));

        return message.Length > 0 ? message : defaultMessage;
    }
}
