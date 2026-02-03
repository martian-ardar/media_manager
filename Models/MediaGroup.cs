using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediaManager.Models;

public class MediaGroup
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public MediaType MediaType { get; set; }
    
    public int? ParentId { get; set; }
    
    [ForeignKey(nameof(ParentId))]
    public virtual MediaGroup? Parent { get; set; }
    
    public virtual ICollection<MediaGroup> Children { get; set; } = new List<MediaGroup>();
    
    public virtual ICollection<MediaItem> Items { get; set; } = new List<MediaItem>();
    
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    public int SortOrder { get; set; }
}

