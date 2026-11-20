namespace KoraPc.Web.Models;

public class Product
{
    
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool InStock { get; set; }
    public byte[]? PhotoBytes { get; set; }
    public string? PhotoContentType { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public string? Socket { get; set; }
    public string? MemoryType { get; set; }
    public string? FormFactor { get; set; }
    public string? StorageType { get; set; }

    public int? Wattage { get; set; }
    public int? RecommendedPsuWattage { get; set; }
    public int? PowerRequirement { get; set; }

    public List<string> SupportedSockets { get; set; } = [];
    public List<string> SupportedFormFactors { get; set; } = [];
}