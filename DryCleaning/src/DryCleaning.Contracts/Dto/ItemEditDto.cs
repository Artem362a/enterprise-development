using System.ComponentModel.DataAnnotations;

namespace DryCleaning.Contracts.Dto;

/// <summary>
/// Данные для создания или изменения изделия
/// </summary>
public class ItemEditDto
{
    /// <summary>
    /// Название изделия
    /// </summary>
    [Required(ErrorMessage = "Укажите название изделия")]
    [MaxLength(100, ErrorMessage = "Название изделия не должно быть длиннее 100 символов")]
    public required string Name { get; set; }
    /// <summary>
    /// Материал изделия
    /// </summary>
    [Required(ErrorMessage = "Укажите материал изделия")]
    [MaxLength(100, ErrorMessage = "Материал изделия не должен быть длиннее 100 символов")]
    public required string Material { get; set; }
    /// <summary>
    /// Идентификатор категории изделия
    /// </summary>
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Идентификатор категории должен быть больше 0")]
    public required int CategoryId { get; set; }
}
