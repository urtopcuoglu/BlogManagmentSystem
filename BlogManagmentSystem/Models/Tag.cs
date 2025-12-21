using System.ComponentModel.DataAnnotations;

namespace BlogManagmentSystem.Models;

/// <summary>
/// Blog yazılarını etiketlemek için kullanılan etiket modeli
/// </summary>
public class Tag
{
    /// <summary>
    /// Etiketin benzersiz kimliği
    /// </summary>
    [Key]
    public int Id { get; set; }
    
    /// <summary>
    /// Etiket adı
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// URL-friendly slug (örn: "csharp")
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Slug { get; set; } = string.Empty;
    
    /// <summary>
    /// Etiket açıklaması
    /// </summary>
    [MaxLength(200)]
    public string? Description { get; set; }
    
    /// <summary>
    /// Etiket rengi (hex kod)
    /// </summary>
    [MaxLength(7)]
    public string? Color { get; set; }
    
    /// <summary>
    /// Etiket oluşturulma tarihi
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation Properties
    
    /// <summary>
    /// Bu etikete sahip blog yazıları
    /// </summary>
    public virtual ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
}

