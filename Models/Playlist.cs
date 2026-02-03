using System.ComponentModel.DataAnnotations;

namespace MediaManager.Models;

public class Playlist
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public MediaType MediaType { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
    
    public virtual ICollection<PlaylistItem> Items { get; set; } = new List<PlaylistItem>();
}

public class PlaylistItem
{
    [Key]
    public int Id { get; set; }
    
    public int PlaylistId { get; set; }
    
    public virtual Playlist? Playlist { get; set; }
    
    public int MediaItemId { get; set; }
    
    public virtual MediaItem? MediaItem { get; set; }
    
    public int Order { get; set; }
    
    public DateTime AddedDate { get; set; } = DateTime.Now;
}

