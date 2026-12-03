namespace KoraPc.Web.Models;

public class   Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string Icon { get; set; } = string.Empty;

    public List<Product> Products { get; set; } = [];
}