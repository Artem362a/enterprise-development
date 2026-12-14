using System.Net;

namespace DryCleaning.Client.Services;

/// <summary>
/// Ошибка обращения к API с текстом, который можно показать пользователю
/// </summary>
/// <param name="message">Сообщение для пользователя</param>
/// <param name="statusCode">Код ответа API или null, если ответ не получен</param>
/// <param name="innerException">Исходная ошибка</param>
public class ApiException(string message, HttpStatusCode? statusCode = null, Exception? innerException = null)
    : Exception(message, innerException)
{
    /// <summary>
    /// Код ответа API или null, если ответ не получен
    /// </summary>
    public HttpStatusCode? StatusCode { get; } = statusCode;
}
