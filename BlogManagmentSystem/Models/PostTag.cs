using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogManagmentSystem.Models;

/// <summary>
/// Blog yazısı ve etiket arasındaki many-to-many ilişkiyi temsil eden junction tablo
/// </summary>
public class PostTag
{
    /// <summary>
    /// Blog yazısı kimliği
    /// </summary>
    [Required]
    public int PostId { get; set; }
    
    /// <summary>
    /// Etiket kimliği
    /// </summary>
    [Required]
    public int TagId { get; set; }
    
    /// <summary>
    /// İlişki oluşturulma tarihi
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation Properties
    
    /// <summary>
    /// İlişkili blog yazısı
    /// </summary>
    [ForeignKey(nameof(PostId))]
    public virtual Post Post { get; set; } = null!;
    
    /// <summary>
    /// İlişkili etiket
    /// </summary>
    [ForeignKey(nameof(TagId))]
    public virtual Tag Tag { get; set; } = null!;
}

