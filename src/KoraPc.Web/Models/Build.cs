//модель одной сборки, которая содержит идентификатор, дату создания и обновления, а также список элементов сборки (BuildItem).
namespace KoraPc.Web.Models;

public class Build
{
    public Guid Id { get; set; }// Guid — 128-битный идентификатор (16 байт, аналог UUID)
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<BuildItem> Items { get; set; } = [];
}
