using CommunityToolkit.Mvvm.ComponentModel;

namespace MediaManager.Models;

public partial class SelectableMediaItem : ObservableObject
{
    [ObservableProperty]
    private bool _isSelected;
    
    [ObservableProperty]
    private MediaItem _item;
    
    public SelectableMediaItem(MediaItem item)
    {
        _item = item;
    }
    
    // Expose MediaItem properties for binding convenience
    public int Id => Item.Id;
    public string FilePath => Item.FilePath;
    public string Name => Item.Name;
    public MediaType MediaType => Item.MediaType;
    public int? GroupId => Item.GroupId;
    public long FileSize => Item.FileSize;
    public TimeSpan? Duration => Item.Duration;
    public string? Artist => Item.Artist;
    public string? Album => Item.Album;
    public int? Width => Item.Width;
    public int? Height => Item.Height;
    public string? ThumbnailPath => Item.ThumbnailPath;
}

