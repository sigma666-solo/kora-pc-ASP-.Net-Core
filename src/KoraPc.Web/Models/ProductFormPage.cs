using System.ComponentModel.DataAnnotations;

namespace KoraPc.Web.Models;

public class ProductFormPage
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Выберите категорию")]
    [Range(1, 10, ErrorMessage = "Категория должна быть от 1 до 10")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Укажите название")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Название: от 2 до 120 символов")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите бренд")]
    [StringLength(60, ErrorMessage = "Бренд не длиннее 60 символов")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Добавьте описание")]
    [StringLength(500, ErrorMessage = "Описание не длиннее 500 символов")]
    public string Description { get; set; } = string.Empty;

    [Range(1, 1_000_000, ErrorMessage = "Цена должна быть больше нуля")]
    public decimal Price { get; set; }

    public bool InStock { get; set; } = true;

    [StringLength(20)]
    public string? Socket { get; set; }

    [StringLength(20)]
    public string? MemoryType { get; set; }

    [StringLength(20)]
    public string? FormFactor { get; set; }

    [StringLength(20)]
    public string? StorageType { get; set; }

    [Range(1, 5000, ErrorMessage = "Мощность должна быть от 1 до 5000 Вт")]
    public int? Wattage { get; set; }

    [Range(1, 5000, ErrorMessage = "Рекомендуемая мощность БП должна быть от 1 до 5000 Вт")]
    public int? RecommendedPsuWattage { get; set; }

    [Range(1, 5000, ErrorMessage = "Потребление должно быть от 1 до 5000 Вт")]
    public int? PowerRequirement { get; set; }

    public IFormFile? Photo { get; set; }

    public string? ExistingPhotoContentType { get; set; }

    public bool HasExistingPhoto => !string.IsNullOrWhiteSpace(ExistingPhotoContentType);

    public List<Category> Categories { get; set; } = [];
}
