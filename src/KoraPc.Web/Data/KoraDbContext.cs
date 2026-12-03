using KoraPc.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace KoraPc.Web.Data;

public class KoraDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Build> Builds => Set<Build>();
    public DbSet<BuildItem> BuildItems => Set<BuildItem>();
    public KoraDbContext(DbContextOptions<KoraDbContext> options) : base(options)
    { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)// описать структуру таблиц и ограничения.Конструктор контекста вызывается при работе приложения, а EF затем использует его конфигурацию при миграции или запросе.
    {
        modelBuilder.Entity<BuildItem>()//выбор таблицы BuildItem и настройка индекса на комбинацию полей BuildId и CategoryId, чтобы обеспечить уникальность каждой пары BuildId и CategoryId в таблице BuildItem.
            .HasIndex(item => new { item.BuildId, item.CategoryId })//создание индекса на комбинацию полей BuildId и CategoryId в таблице BuildItem. Индексы ускоряют поиск данных в базе данных.
            .IsUnique();//уникальность индекса гарантирует, что каждая комбинация BuildId и CategoryId будет уникальной в таблице BuildItem, предотвращая дублирование записей для одной сборки и категории.
        modelBuilder.Entity<Product>()
            .Property(product => product.Price)
            .HasPrecision(12, 2);//установка точности и масштаба для свойства Price в сущности Product. 

        modelBuilder.Entity<BuildItem>()
            .HasOne(item => item.Build)
            .WithMany(build => build.Items)
            .HasForeignKey(item => item.BuildId)
            .OnDelete(DeleteBehavior.Cascade);//установка каскадного удаления для связи между сущностями Build и BuildItem. Когда запись в таблице Build удаляется, все связанные записи в таблице BuildItem также будут автоматически удалены. 

        modelBuilder.Entity<BuildItem>()
            .HasOne(item => item.Category)
            .WithMany()
            .HasForeignKey(item => item.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BuildItem>()
            .HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>()
            .HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}