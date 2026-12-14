namespace DryCleaning.Client.Services;

/// <summary>
/// Состояние запроса на странице: признак выполнения и сообщение о результате
/// </summary>
public class RequestState
{
    /// <summary>
    /// Запрос выполняется
    /// </summary>
    public bool IsBusy { get; private set; }

    /// <summary>
    /// Сообщение об ошибке
    /// </summary>
    public string? Error { get; private set; }

    /// <summary>
    /// Сообщение об успешном выполнении
    /// </summary>
    public string? Success { get; private set; }

    /// <summary>
    /// Выполняет запрос. Прошлое сообщение сбрасывается до запроса, новое появляется после него
    /// </summary>
    /// <param name="action">Запрос к API</param>
    /// <param name="successMessage">Сообщение, которое нужно показать после успешного выполнения</param>
    /// <returns>True — запрос выполнен, False — произошла ошибка или предыдущий запрос ещё не закончен</returns>
    public async Task<bool> RunAsync(Func<Task> action, string? successMessage = null)
    {
        if (IsBusy)
        {
            return false;
        }

        Clear();
        IsBusy = true;

        try
        {
            await action();
            Success = successMessage;
            return true;
        }
        catch (ApiException exception)
        {
            Error = exception.Message;
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Показывает ошибку, обнаруженную до отправки запроса
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    public void Fail(string message)
    {
        Clear();
        Error = message;
    }

    /// <summary>
    /// Сбрасывает сообщения
    /// </summary>
    public void Clear()
    {
        Error = null;
        Success = null;
    }
}
