using Microsoft.AspNetCore.Identity;

namespace BlogManagmentSystem.Models;

/// <summary>
/// Blog yönetim sistemi için özelleştirilmiş kullanıcı modeli
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Kullanıcının tam adı
    /// </summary>
    public string? FullName { get; set; }
    
    /// <summary>
    /// Kullanıcının profil resmi URL'i
    /// </summary>
    public string? ProfileImageUrl { get; set; }
    
    /// <summary>
    /// Kullanıcı hakkında kısa biyografi
    /// </summary>
    public string? Bio { get; set; }
    
    /// <summary>
    /// Hesap oluşturulma tarihi
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Son güncelleme tarihi
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation Properties
    
    /// <summary>
    /// Kullanıcının yazar profili (eğer yazarsa)
    /// </summary>
    public virtual Author? AuthorProfile { get; set; }
    
    /// <summary>
    /// Kullanıcının oluşturduğu blog yazıları
    /// </summary>
    public virtual ICollection<Post> CreatedPosts { get; set; } = new List<Post>();
    
    /// <summary>
    /// Kullanıcının güncellediği blog yazıları
    /// </summary>
    public virtual ICollection<Post> UpdatedPosts { get; set; } = new List<Post>();
}

