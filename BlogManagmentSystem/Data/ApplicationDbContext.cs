using BlogManagmentSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogManagmentSystem.Data;

/// <summary>
/// Blog yönetim sistemi için veritabanı bağlamı
/// Identity desteği ile birlikte EF Core DbContext
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Model oluşturulurken çağrılır - veritabanı yapılandırması
    /// </summary>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Identity tabloları için özel yapılandırmalar buraya eklenebilir
        // Örneğin: tablo isimleri, indeksler, ilişkiler vb.
        
        // ApplicationUser için özel yapılandırma
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.Bio).HasMaxLength(1000);
            entity.Property(e => e.ProfileImageUrl).HasMaxLength(500);
        });
    }
    
    // Gelecekte blog, kategori, yorum gibi DbSet'ler buraya eklenecek
    // public DbSet<BlogPost> BlogPosts { get; set; }
    // public DbSet<Category> Categories { get; set; }
    // public DbSet<Comment> Comments { get; set; }
}

