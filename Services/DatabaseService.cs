using System.IO;
using Microsoft.EntityFrameworkCore;
using MediaManager.Models;

namespace MediaManager.Services;

public class MediaDbContext : DbContext
{
    public DbSet<MediaItem> MediaItems { get; set; } = null!;
    public DbSet<MediaGroup> MediaGroups { get; set; } = null!;
    public DbSet<Playlist> Playlists { get; set; } = null!;
    public DbSet<PlaylistItem> PlaylistItems { get; set; } = null!;
    
    private readonly string _dbPath;
    
    public MediaDbContext()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appFolder = Path.Combine(appData, "MediaManager");
        Directory.CreateDirectory(appFolder);
        _dbPath = Path.Combine(appFolder, "media.db");
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_dbPath}");
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MediaGroup>()
            .HasMany(g => g.Children)
            .WithOne(g => g.Parent)
            .HasForeignKey(g => g.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
            
        modelBuilder.Entity<MediaGroup>()
            .HasMany(g => g.Items)
            .WithOne(i => i.Group)
            .HasForeignKey(i => i.GroupId)
            .OnDelete(DeleteBehavior.SetNull);
            
        modelBuilder.Entity<PlaylistItem>()
            .HasOne(pi => pi.Playlist)
            .WithMany(p => p.Items)
            .HasForeignKey(pi => pi.PlaylistId)
            .OnDelete(DeleteBehavior.Cascade);
            
        modelBuilder.Entity<PlaylistItem>()
            .HasOne(pi => pi.MediaItem)
            .WithMany()
            .HasForeignKey(pi => pi.MediaItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class DatabaseService
{
    private readonly MediaDbContext _context;
    
    public DatabaseService()
    {
        _context = new MediaDbContext();
        _context.Database.EnsureCreated();
    }
    
    // Media Items
    public async Task<List<MediaItem>> GetMediaItemsAsync(MediaType? type = null, int? groupId = null)
    {
        var query = _context.MediaItems.AsQueryable();
        
        if (type.HasValue)
            query = query.Where(m => m.MediaType == type.Value);
            
        if (groupId.HasValue)
            query = query.Where(m => m.GroupId == groupId.Value);
        else
            query = query.Where(m => m.GroupId == null);
            
        return await query.OrderBy(m => m.Name).ToListAsync();
    }
    
    public async Task<MediaItem?> GetMediaItemAsync(int id)
    {
        return await _context.MediaItems.FindAsync(id);
    }
    
    public async Task<MediaItem> AddMediaItemAsync(MediaItem item)
    {
        _context.MediaItems.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }
    
    public async Task UpdateMediaItemAsync(MediaItem item)
    {
        _context.MediaItems.Update(item);
        await _context.SaveChangesAsync();
    }
    
    public async Task DeleteMediaItemAsync(int id)
    {
        var item = await _context.MediaItems.FindAsync(id);
        if (item != null)
        {
            _context.MediaItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    
    // Media Groups
    public async Task<List<MediaGroup>> GetMediaGroupsAsync(MediaType? type = null, int? parentId = null)
    {
        var query = _context.MediaGroups.AsQueryable();
        
        if (type.HasValue)
            query = query.Where(g => g.MediaType == type.Value);
            
        if (parentId.HasValue)
            query = query.Where(g => g.ParentId == parentId.Value);
        else
            query = query.Where(g => g.ParentId == null);
            
        return await query.OrderBy(g => g.SortOrder).ThenBy(g => g.Name).ToListAsync();
    }
    
    public async Task<MediaGroup?> GetMediaGroupWithItemsAsync(int id)
    {
        return await _context.MediaGroups
            .Include(g => g.Items)
            .Include(g => g.Children)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<MediaGroup?> GetMediaGroupAsync(int id)
    {
        return await _context.MediaGroups.FirstOrDefaultAsync(g => g.Id == id);
    }
    
    public async Task<MediaGroup> AddMediaGroupAsync(MediaGroup group)
    {
        _context.MediaGroups.Add(group);
        await _context.SaveChangesAsync();
        return group;
    }
    
    public async Task UpdateMediaGroupAsync(MediaGroup group)
    {
        _context.MediaGroups.Update(group);
        await _context.SaveChangesAsync();
    }
    
    public async Task DeleteMediaGroupAsync(int id)
    {
        var group = await _context.MediaGroups
            .Include(g => g.Items)
            .Include(g => g.Children)
            .FirstOrDefaultAsync(g => g.Id == id);
            
        if (group != null)
        {
            // Move items to ungrouped
            foreach (var item in group.Items)
            {
                item.GroupId = null;
            }
            
            // Move children to parent
            foreach (var child in group.Children)
            {
                child.ParentId = group.ParentId;
            }
            
            _context.MediaGroups.Remove(group);
            await _context.SaveChangesAsync();
        }
    }
    
    // Playlists
    public async Task<List<Playlist>> GetPlaylistsAsync(MediaType type)
    {
        return await _context.Playlists
            .Where(p => p.MediaType == type)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }
    
    public async Task<Playlist?> GetPlaylistWithItemsAsync(int id)
    {
        return await _context.Playlists
            .Include(p => p.Items)
            .ThenInclude(pi => pi.MediaItem)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
    
    public async Task<Playlist> AddPlaylistAsync(Playlist playlist)
    {
        _context.Playlists.Add(playlist);
        await _context.SaveChangesAsync();
        return playlist;
    }
    
    public async Task UpdatePlaylistAsync(Playlist playlist)
    {
        playlist.ModifiedDate = DateTime.Now;
        _context.Playlists.Update(playlist);
        await _context.SaveChangesAsync();
    }
    
    public async Task DeletePlaylistAsync(int id)
    {
        var playlist = await _context.Playlists.FindAsync(id);
        if (playlist != null)
        {
            _context.Playlists.Remove(playlist);
            await _context.SaveChangesAsync();
        }
    }
    
    public async Task AddToPlaylistAsync(int playlistId, int mediaItemId)
    {
        var maxOrder = await _context.PlaylistItems
            .Where(pi => pi.PlaylistId == playlistId)
            .MaxAsync(pi => (int?)pi.Order) ?? 0;
            
        var playlistItem = new PlaylistItem
        {
            PlaylistId = playlistId,
            MediaItemId = mediaItemId,
            Order = maxOrder + 1
        };
        
        _context.PlaylistItems.Add(playlistItem);
        await _context.SaveChangesAsync();
    }
    
    public async Task RemoveFromPlaylistAsync(int playlistItemId)
    {
        var item = await _context.PlaylistItems.FindAsync(playlistItemId);
        if (item != null)
        {
            _context.PlaylistItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    
    public async Task ReorderPlaylistItemAsync(int playlistItemId, int newOrder)
    {
        var item = await _context.PlaylistItems.FindAsync(playlistItemId);
        if (item != null)
        {
            item.Order = newOrder;
            await _context.SaveChangesAsync();
        }
    }
}

