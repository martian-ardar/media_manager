using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediaManager.Models;

public enum MediaType
{
    Image,
    Music,
    Video
}

public class MediaItem
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string FilePath { get; set; } = string.Empty;
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public MediaType MediaType { get; set; }
    
    public int? GroupId { get; set; }
    
    [ForeignKey(nameof(GroupId))]
    public virtual MediaGroup? Group { get; set; }
    
    public DateTime AddedDate { get; set; } = DateTime.Now;
    
    public string? ThumbnailPath { get; set; }
    
    // Additional metadata
    public long FileSize { get; set; }
    
    public TimeSpan? Duration { get; set; }
    
    // Music specific
    public string? Artist { get; set; }
    
    public string? Album { get; set; }
    
    public int? Year { get; set; }
    
    // Image specific
    public int? Width { get; set; }
    
    public int? Height { get; set; }
}

