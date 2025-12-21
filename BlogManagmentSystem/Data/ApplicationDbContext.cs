﻿using BlogManagmentSystem.Models;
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

    // DbSets - Veritabanı tabloları
    
    /// <summary>
    /// Blog yazıları tablosu
    /// </summary>
    public DbSet<Post> Posts { get; set; }
    
    /// <summary>
    /// Kategoriler tablosu
    /// </summary>
    public DbSet<Category> Categories { get; set; }
    
    /// <summary>
    /// Yazarlar tablosu
    /// </summary>
    public DbSet<Author> Authors { get; set; }
    
    /// <summary>
    /// Etiketler tablosu
    /// </summary>
    public DbSet<Tag> Tags { get; set; }
    
    /// <summary>
    /// Blog yazısı-etiket ilişkileri tablosu
    /// </summary>
    public DbSet<PostTag> PostTags { get; set; }

    /// <summary>
    /// Model oluşturulurken çağrılır - veritabanı yapılandırması
    /// </summary>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // ApplicationUser yapılandırması
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.Bio).HasMaxLength(1000);
            entity.Property(e => e.ProfileImageUrl).HasMaxLength(500);
            
            // İlişkiler
            entity.HasOne(u => u.AuthorProfile)
                .WithOne(a => a.User)
                .HasForeignKey<Author>(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            
            entity.HasMany(u => u.CreatedPosts)
                .WithOne(p => p.CreatedByUser)
                .HasForeignKey(p => p.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
            
            entity.HasMany(u => u.UpdatedPosts)
                .WithOne(p => p.UpdatedByUser)
                .HasForeignKey(p => p.UpdatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
        
        // Post yapılandırması
        builder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Content).IsRequired();
            
            // Slug için unique index
            entity.HasIndex(e => e.Slug).IsUnique();
            
            // Yayınlanma durumu ve tarihi için index
            entity.HasIndex(e => new { e.Status, e.PublishedAt });
            
            // İlişkiler
            entity.HasOne(p => p.Author)
                .WithMany(a => a.Posts)
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(p => p.Category)
                .WithMany(c => c.Posts)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });
        
        // Category yapılandırması
        builder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            
            // Slug için unique index
            entity.HasIndex(e => e.Slug).IsUnique();
            
            // Name için index
            entity.HasIndex(e => e.Name);
        });
        
        // Author yapılandırması
        builder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            
            // Email için unique index
            entity.HasIndex(e => e.Email).IsUnique();
            
            // UserId için index
            entity.HasIndex(e => e.UserId);
        });
        
        // Tag yapılandırması
        builder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(50);
            
            // Slug için unique index
            entity.HasIndex(e => e.Slug).IsUnique();
            
            // Name için index
            entity.HasIndex(e => e.Name);
        });
        
        // PostTag yapılandırması (Many-to-Many junction table)
        builder.Entity<PostTag>(entity =>
        {
            // Composite primary key
            entity.HasKey(pt => new { pt.PostId, pt.TagId });
            
            // İlişkiler
            entity.HasOne(pt => pt.Post)
                .WithMany(p => p.PostTags)
                .HasForeignKey(pt => pt.PostId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(pt => pt.Tag)
                .WithMany(t => t.PostTags)
                .HasForeignKey(pt => pt.TagId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Index'ler
            entity.HasIndex(pt => pt.PostId);
            entity.HasIndex(pt => pt.TagId);
        });
    }
}

