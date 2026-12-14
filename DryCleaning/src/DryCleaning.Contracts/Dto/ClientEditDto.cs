using System.ComponentModel.DataAnnotations;
namespace DryCleaning.Contracts.Dto;

/// <summary>
/// Данные для создания или изменения клиента
/// </summary>
public class ClientEditDto
{
    /// <summary>
    /// Полное имя клиента
    /// </summary>
    [Required(ErrorMessage = "Укажите полное имя клиента")]
    [MaxLength(100, ErrorMessage = "Полное имя не должно быть длиннее 100 символов")]
    public required string FullName { get; set; }

    /// <summary>
    /// Номер телефона клиента
    /// </summary>
    [Required(ErrorMessage = "Укажите номер телефона")]
    [MaxLength(20, ErrorMessage = "Номер телефона не должен быть длиннее 20 символов")]
    [Phone(ErrorMessage = "Некорректный номер телефона")]
    public required string PhoneNumber { get; set; }
}
