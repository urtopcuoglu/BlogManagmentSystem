using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogManagmentSystem.Models;

/// <summary>
/// Blog yazısı modeli
/// </summary>
public class Post
{
    /// <summary>
    /// Blog yazısının benzersiz kimliği
    /// </summary>
    [Key]
    public int Id { get; set; }
    
    /// <summary>
    /// Blog yazısının başlığı
    /// </summary>
    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// URL-friendly slug (örn: "ilk-blog-yazim")
    /// </summary>
    [Required]
    [MaxLength(300)]
    public string Slug { get; set; } = string.Empty;
    
    /// <summary>
    /// Blog yazısının kısa özeti
    /// </summary>
    [MaxLength(500)]
    public string? Summary { get; set; }
    
    /// <summary>
    /// Blog yazısının tam içeriği (HTML veya Markdown)
    /// </summary>
    [Required]
    public string Content { get; set; } = string.Empty;
    
    /// <summary>
    /// Öne çıkan görsel URL'i
    /// </summary>
    [MaxLength(500)]
    public string? FeaturedImageUrl { get; set; }
    
    /// <summary>
    /// Meta açıklama (SEO için)
    /// </summary>
    [MaxLength(160)]
    public string? MetaDescription { get; set; }
    
    /// <summary>
    /// Meta anahtar kelimeler (SEO için)
    /// </summary>
    [MaxLength(500)]
    public string? MetaKeywords { get; set; }
    
    /// <summary>
    /// Yazının yayınlanma durumu
    /// </summary>
    public PostStatus Status { get; set; } = PostStatus.Draft;
    
    /// <summary>
    /// Yazı yayınlandı mı?
    /// </summary>
    public bool IsPublished { get; set; } = false;
    
    /// <summary>
    /// Yayınlanma tarihi
    /// </summary>
    public DateTime? PublishedAt { get; set; }
    
    /// <summary>
    /// Okunma sayısı
    /// </summary>
    public int ViewCount { get; set; } = 0;
    
    /// <summary>
    /// Beğeni sayısı
    /// </summary>
    public int LikeCount { get; set; } = 0;
    
    /// <summary>
    /// Tahmini okuma süresi (dakika)
    /// </summary>
    public int ReadingTimeMinutes { get; set; }
    
    /// <summary>
    /// Yorumlara izin verilsin mi?
    /// </summary>
    public bool AllowComments { get; set; } = true;
    
    /// <summary>
    /// Öne çıkarılmış yazı mı?
    /// </summary>
    public bool IsFeatured { get; set; } = false;
    
    /// <summary>
    /// Yazı oluşturulma tarihi
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Son güncelleme tarihi
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    // Foreign Keys
    
    /// <summary>
    /// Yazarın kimliği
    /// </summary>
    [Required]
    public int AuthorId { get; set; }
    
    /// <summary>
    /// Kategorinin kimliği
    /// </summary>
    public int? CategoryId { get; set; }
    
    /// <summary>
    /// Yazıyı oluşturan kullanıcının kimliği
    /// </summary>
    public string? CreatedByUserId { get; set; }
    
    /// <summary>
    /// Son güncelleyen kullanıcının kimliği
    /// </summary>
    public string? UpdatedByUserId { get; set; }
    
    // Navigation Properties
    
    /// <summary>
    /// Yazının yazarı
    /// </summary>
    [ForeignKey(nameof(AuthorId))]
    public virtual Author Author { get; set; } = null!;
    
    /// <summary>
    /// Yazının kategorisi
    /// </summary>
    [ForeignKey(nameof(CategoryId))]
    public virtual Category? Category { get; set; }
    
    /// <summary>
    /// Yazıyı oluşturan kullanıcı
    /// </summary>
    [ForeignKey(nameof(CreatedByUserId))]
    public virtual ApplicationUser? CreatedByUser { get; set; }
    
    /// <summary>
    /// Son güncelleyen kullanıcı
    /// </summary>
    [ForeignKey(nameof(UpdatedByUserId))]
    public virtual ApplicationUser? UpdatedByUser { get; set; }
    
    /// <summary>
    /// Yazıya ait etiketler
    /// </summary>
    public virtual ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
}

/// <summary>
/// Blog yazısının yayınlanma durumu
/// </summary>
public enum PostStatus
{
    /// <summary>
    /// Taslak
    /// </summary>
    Draft = 0,
    
    /// <summary>
    /// Yayınlandı
    /// </summary>
    Published = 1,
    
    /// <summary>
    /// Arşivlendi
    /// </summary>
    Archived = 2,
    
    /// <summary>
    /// Zamanlanmış
    /// </summary>
    Scheduled = 3
}

