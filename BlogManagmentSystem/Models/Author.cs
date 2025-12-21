using System.ComponentModel.DataAnnotations;

namespace BlogManagmentSystem.Models;

/// <summary>
/// Blog yazarı modeli - Kullanıcılardan bağımsız yazar bilgileri
/// </summary>
public class Author
{
    /// <summary>
    /// Yazarın benzersiz kimliği
    /// </summary>
    [Key]
    public int Id { get; set; }
    
    /// <summary>
    /// Yazarın tam adı
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;
    
    /// <summary>
    /// Yazarın e-posta adresi
    /// </summary>
    [Required]
    [MaxLength(256)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Yazar hakkında biyografi
    /// </summary>
    [MaxLength(1000)]
    public string? Bio { get; set; }
    
    /// <summary>
    /// Yazarın profil resmi URL'i
    /// </summary>
    [MaxLength(500)]
    public string? ProfileImageUrl { get; set; }
    
    /// <summary>
    /// Yazarın web sitesi
    /// </summary>
    [MaxLength(500)]
    public string? WebsiteUrl { get; set; }
    
    /// <summary>
    /// Yazarın Twitter kullanıcı adı
    /// </summary>
    [MaxLength(100)]
    public string? TwitterHandle { get; set; }
    
    /// <summary>
    /// Yazarın LinkedIn profil URL'i
    /// </summary>
    [MaxLength(500)]
    public string? LinkedInUrl { get; set; }
    
    /// <summary>
    /// Yazarın aktif olup olmadığı
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Yazar kaydı oluşturulma tarihi
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Son güncelleme tarihi
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    /// <summary>
    /// İlişkili kullanıcı kimliği (opsiyonel - bir yazar bir kullanıcıya bağlı olabilir)
    /// </summary>
    public string? UserId { get; set; }
    
    // Navigation Properties
    
    /// <summary>
    /// İlişkili kullanıcı hesabı
    /// </summary>
    public virtual ApplicationUser? User { get; set; }
    
    /// <summary>
    /// Yazarın yazdığı blog yazıları
    /// </summary>
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
}

