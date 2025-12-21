using System.ComponentModel.DataAnnotations;

namespace BlogManagmentSystem.Models;

/// <summary>
/// Blog yazılarını kategorize etmek için kullanılan kategori modeli
/// </summary>
public class Category
{
    /// <summary>
    /// Kategorinin benzersiz kimliği
    /// </summary>
    [Key]
    public int Id { get; set; }
    
    /// <summary>
    /// Kategori adı
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Kategori açıklaması
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }
    
    /// <summary>
    /// URL-friendly slug (örn: "teknoloji-haberleri")
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Slug { get; set; } = string.Empty;
    
    /// <summary>
    /// Kategori rengi (hex kod)
    /// </summary>
    [MaxLength(7)]
    public string? Color { get; set; }
    
    /// <summary>
    /// Kategorinin aktif olup olmadığı
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Kategori oluşturulma tarihi
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Son güncelleme tarihi
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation Properties
    
    /// <summary>
    /// Bu kategoriye ait blog yazıları
    /// </summary>
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
}

