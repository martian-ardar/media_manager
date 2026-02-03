using System.IO;
using System.Linq;
using MediaManager.Models;
using TagLib;

namespace MediaManager.Services;

public class MediaService
{
    private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
    private static readonly string[] MusicExtensions = { ".mp3", ".wav", ".flac", ".m4a", ".wma", ".ogg" };
    private static readonly string[] VideoExtensions = { ".mp4", ".avi", ".mkv", ".wmv", ".mov", ".webm" };
    
    public MediaType? GetMediaType(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        
        if (ImageExtensions.Contains(ext))
            return MediaType.Image;
        if (MusicExtensions.Contains(ext))
            return MediaType.Music;
        if (VideoExtensions.Contains(ext))
            return MediaType.Video;
            
        return null;
    }
    
    public async Task<MediaItem?> CreateMediaItemAsync(string filePath)
    {
        var mediaType = GetMediaType(filePath);
        if (mediaType == null)
            return null;
            
        var fileInfo = new FileInfo(filePath);
        if (!fileInfo.Exists)
            return null;
            
        var item = new MediaItem
        {
            FilePath = filePath,
            Name = Path.GetFileNameWithoutExtension(filePath),
            MediaType = mediaType.Value,
            FileSize = fileInfo.Length,
            AddedDate = DateTime.Now
        };
        
        await Task.Run(() =>
        {
            try
            {
                switch (mediaType)
                {
                    case MediaType.Image:
                        ExtractImageMetadata(item);
                        break;
                    case MediaType.Music:
                        ExtractMusicMetadata(item);
                        break;
                    case MediaType.Video:
                        ExtractVideoMetadata(item);
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Metadata extraction error: {ex.Message}");
            }
        });
        
        return item;
    }
    
    private void ExtractImageMetadata(MediaItem item)
    {
        try
        {
            using var image = System.Drawing.Image.FromFile(item.FilePath);
            item.Width = image.Width;
            item.Height = image.Height;
        }
        catch
        {
            // Ignore image loading errors
        }
    }
    
    private void ExtractMusicMetadata(MediaItem item)
    {
        try
        {
            using var file = TagLib.File.Create(item.FilePath);
            item.Duration = file.Properties.Duration;
            item.Artist = file.Tag.FirstPerformer;
            item.Album = file.Tag.Album;
            item.Year = file.Tag.Year > 0 ? (int?)file.Tag.Year : null;
            
            if (!string.IsNullOrEmpty(file.Tag.Title))
            {
                item.Name = file.Tag.Title;
            }
        }
        catch
        {
            // Ignore tag reading errors
        }
    }
    
    private void ExtractVideoMetadata(MediaItem item)
    {
        try
        {
            using var file = TagLib.File.Create(item.FilePath);
            item.Duration = file.Properties.Duration;
            item.Width = file.Properties.VideoWidth;
            item.Height = file.Properties.VideoHeight;
        }
        catch
        {
            // Ignore metadata reading errors
        }
    }
    
    public async Task<List<MediaItem>> ScanFolderAsync(string folderPath, MediaType? filterType = null)
    {
        var items = new List<MediaItem>();
        
        if (!Directory.Exists(folderPath))
            return items;
            
        var allExtensions = filterType switch
        {
            MediaType.Image => ImageExtensions,
            MediaType.Music => MusicExtensions,
            MediaType.Video => VideoExtensions,
            _ => ImageExtensions.Concat(MusicExtensions).Concat(VideoExtensions).ToArray()
        };
        
        var files = Directory.EnumerateFiles(folderPath, "*.*", SearchOption.AllDirectories)
            .Where(f => allExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()));
            
        foreach (var file in files)
        {
            var item = await CreateMediaItemAsync(file);
            if (item != null)
            {
                items.Add(item);
            }
        }
        
        return items;
    }
}

