namespace DryCleaning.Client.Services;

/// <summary>
/// Описание ошибки из ответа API в формате ProblemDetails.
/// Своя модель нужна потому, что класс ProblemDetails из ASP.NET Core в Blazor WebAssembly недоступен
/// </summary>
public class ApiProblem
{
    /// <summary>
    /// Краткое описание ошибки
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Подробности ошибки
    /// </summary>
    public string? Detail { get; set; }

    /// <summary>
    /// Ошибки проверки данных: название поля и сообщения по нему
    /// </summary>
    public Dictionary<string, string[]>? Errors { get; set; }
}
