using System.Globalization;
using DryCleaning.Domain.Shared.Enum;

namespace DryCleaning.Client.Helpers;

/// <summary>
/// Представление данных на страницах: русские названия перечислений, даты и деньги
/// </summary>
public static class DisplayFormat
{
    /// <summary>
    /// Возвращает русское название вида чистки
    /// </summary>
    /// <param name="type">Вид чистки</param>
    /// <returns>Название для показа на странице</returns>
    public static string Name(CleaningType type) => type switch
    {
        CleaningType.DryCleaning => "Химчистка",
        CleaningType.WetCleaning => "Аквачистка",
        CleaningType.SteamCleaning => "Паровая обработка",
        CleaningType.HandWash => "Ручная стирка",
        CleaningType.Ironing => "Глажение",
        _ => $"Неизвестный вид ({(int)type})"
    };

    /// <summary>
    /// Возвращает русское название статуса заказа
    /// </summary>
    /// <param name="status">Статус заказа</param>
    /// <returns>Название для показа на странице</returns>
    public static string Name(OrderStatus status) => status switch
    {
        OrderStatus.Accepted => "Принят",
        OrderStatus.InProgress => "В обработке",
        OrderStatus.Completed => "Выполнен",
        OrderStatus.Issued => "Выдан",
        OrderStatus.Cancelled => "Отменён",
        _ => $"Неизвестный статус ({(int)status})"
    };

    /// <summary>
    /// Форматирует дату в часовом поясе пользователя. API возвращает даты в UTC
    /// </summary>
    /// <param name="date">Дата из ответа API</param>
    /// <returns>Дата вида 31.12.2026 или прочерк, если даты нет</returns>
    public static string Date(DateTime? date) =>
        date?.ToLocalTime().ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) ?? "—";

    /// <summary>
    /// Форматирует дату и время в часовом поясе пользователя
    /// </summary>
    /// <param name="date">Дата из ответа API</param>
    /// <returns>Дата и время вида 31.12.2026 23:59</returns>
    public static string DateAndTime(DateTime date) =>
        date.ToLocalTime().ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);

    /// <summary>
    /// Форматирует денежную сумму в рублях. Русская культура задана при запуске приложения в index.html
    /// </summary>
    /// <param name="amount">Сумма</param>
    /// <returns>Сумма вида 1 500,00 ₽</returns>
    public static string Money(decimal amount) => amount.ToString("C2", CultureInfo.CurrentCulture);

    /// <summary>
    /// Форматирует длительность в днях
    /// </summary>
    /// <param name="days">Количество дней</param>
    /// <returns>Длительность вида 19 дн. или 2,5 дн.</returns>
    public static string Days(double days) => $"{days.ToString("0.#", CultureInfo.CurrentCulture)} дн.";

    /// <summary>
    /// Форматирует дату для параметра запроса к API независимо от языка браузера
    /// </summary>
    /// <param name="date">Дата</param>
    /// <returns>Дата вида 2026-12-31</returns>
    public static string QueryDate(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
