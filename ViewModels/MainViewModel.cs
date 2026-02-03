using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediaManager.Models;
using MediaManager.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace MediaManager.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;
    private readonly MediaService _mediaService;
    private readonly PlaybackService _playbackService;
    
    [ObservableProperty]
    private string _currentView = "Images";
    
    [ObservableProperty]
    private ObservableCollection<MediaGroup> _imageGroups = new();
    
    [ObservableProperty]
    private ObservableCollection<MediaGroup> _musicGroups = new();
    
    [ObservableProperty]
    private ObservableCollection<MediaGroup> _videoGroups = new();
    
    [ObservableProperty]
    private ObservableCollection<Playlist> _musicPlaylists = new();
    
    [ObservableProperty]
    private ObservableCollection<Playlist> _videoPlaylists = new();
    
    [ObservableProperty]
    private MediaGroup? _selectedGroup;
    
    [ObservableProperty]
    private Playlist? _selectedPlaylist;
    
    [ObservableProperty]
    private ObservableCollection<SelectableMediaItem> _currentMediaItems = new();
    
    [ObservableProperty]
    private ObservableCollection<MediaGroup> _currentGroups = new();
    
    [ObservableProperty]
    private ObservableCollection<MediaGroup> _breadcrumbGroups = new();
    
    [ObservableProperty]
    private SelectableMediaItem? _selectedMediaItem;
    
    [ObservableProperty]
    private bool _isLoading;
    
    [ObservableProperty]
    private bool _hasSelectedItems;
    
    [ObservableProperty]
    private int _selectedCount;
    
    private int _lastSelectedIndex = -1;
    
    public PlaybackService PlaybackService => _playbackService;
    
    public MainViewModel()
    {
        _databaseService = new DatabaseService();
        _mediaService = new MediaService();
        _playbackService = new PlaybackService();
        
        _playbackService.PlaybackEnded += OnPlaybackEnded;
        
        _ = LoadDataAsync();
    }
    
    private async Task LoadDataAsync()
    {
        IsLoading = true;
        
        try
        {
            var imageGroups = await _databaseService.GetMediaGroupsAsync(MediaType.Image);
            var musicGroups = await _databaseService.GetMediaGroupsAsync(MediaType.Music);
            var videoGroups = await _databaseService.GetMediaGroupsAsync(MediaType.Video);
            
            ImageGroups = new ObservableCollection<MediaGroup>(imageGroups);
            MusicGroups = new ObservableCollection<MediaGroup>(musicGroups);
            VideoGroups = new ObservableCollection<MediaGroup>(videoGroups);
            
            var musicPlaylists = await _databaseService.GetPlaylistsAsync(MediaType.Music);
            var videoPlaylists = await _databaseService.GetPlaylistsAsync(MediaType.Video);
            
            MusicPlaylists = new ObservableCollection<Playlist>(musicPlaylists);
            VideoPlaylists = new ObservableCollection<Playlist>(videoPlaylists);
            
            await LoadMediaItemsAsync();
        }
        finally
        {
            IsLoading = false;
        }
    }
    
    private async Task LoadMediaItemsAsync()
    {
        var mediaType = CurrentView switch
        {
            "Images" => MediaType.Image,
            "Music" => MediaType.Music,
            "Videos" => MediaType.Video,
            _ => MediaType.Image
        };
        
        var items = await _databaseService.GetMediaItemsAsync(mediaType, SelectedGroup?.Id);
        CurrentMediaItems = new ObservableCollection<SelectableMediaItem>(
            items.Select(i => new SelectableMediaItem(i)));

        var groups = await _databaseService.GetMediaGroupsAsync(mediaType, SelectedGroup?.Id);
        CurrentGroups = new ObservableCollection<MediaGroup>(groups);
        BreadcrumbGroups = new ObservableCollection<MediaGroup>();
        
        UpdateSelectionState();
    }
    
    public void UpdateSelectionState()
    {
        var selected = CurrentMediaItems.Where(i => i.IsSelected).ToList();
        SelectedCount = selected.Count;
        HasSelectedItems = SelectedCount > 0;
    }
    
    [RelayCommand]
    private void SelectAll()
    {
        foreach (var item in CurrentMediaItems)
        {
            item.IsSelected = true;
        }
        UpdateSelectionState();
    }
    
    [RelayCommand]
    private void DeselectAll()
    {
        foreach (var item in CurrentMediaItems)
        {
            item.IsSelected = false;
        }
        _lastSelectedIndex = -1;
        UpdateSelectionState();
    }
    
    public void HandleItemClick(SelectableMediaItem item, bool isShiftPressed, bool isCtrlPressed)
    {
        int clickedIndex = CurrentMediaItems.IndexOf(item);
        
        if (isShiftPressed && _lastSelectedIndex >= 0)
        {
            // Range selection: select all items between last selected and current
            int start = Math.Min(_lastSelectedIndex, clickedIndex);
            int end = Math.Max(_lastSelectedIndex, clickedIndex);
            
            // If ctrl is not pressed, deselect all first
            if (!isCtrlPressed)
            {
                foreach (var i in CurrentMediaItems)
                {
                    i.IsSelected = false;
                }
            }
            
            // Select the range
            for (int i = start; i <= end; i++)
            {
                CurrentMediaItems[i].IsSelected = true;
            }
        }
        else if (isCtrlPressed)
        {
            // Toggle selection for this item
            item.IsSelected = !item.IsSelected;
            _lastSelectedIndex = clickedIndex;
        }
        else
        {
            // Normal click - just update last selected index
            // The checkbox handles the toggle
            _lastSelectedIndex = clickedIndex;
        }
        
        UpdateSelectionState();
    }
    
    public void HandleRangeSelect(int startIndex, int endIndex)
    {
        if (startIndex < 0 || endIndex < 0) return;
        
        int start = Math.Min(startIndex, endIndex);
        int end = Math.Max(startIndex, endIndex);
        
        for (int i = start; i <= end && i < CurrentMediaItems.Count; i++)
        {
            CurrentMediaItems[i].IsSelected = true;
        }
        
        UpdateSelectionState();
    }
    
    [RelayCommand]
    private async Task SwitchView(string view)
    {
        CurrentView = view;
        SelectedGroup = null;
        SelectedPlaylist = null;
        await LoadMediaItemsAsync();
    }
    
    [RelayCommand]
    private async Task SelectGroup(MediaGroup? group)
    {
        SelectedGroup = group;
        SelectedPlaylist = null;
        
        if (group != null)
        {
            var groupWithItems = await _databaseService.GetMediaGroupWithItemsAsync(group.Id);
            if (groupWithItems != null)
            {
                CurrentMediaItems = new ObservableCollection<SelectableMediaItem>(
                    groupWithItems.Items.Select(i => new SelectableMediaItem(i)));
            }

            var childGroups = await _databaseService.GetMediaGroupsAsync(group.MediaType, group.Id);
            CurrentGroups = new ObservableCollection<MediaGroup>(childGroups);
            await BuildBreadcrumbAsync(group);
        }
        else
        {
            await LoadMediaItemsAsync();
        }
        UpdateSelectionState();
    }
    
    [RelayCommand]
    private async Task SelectPlaylist(Playlist? playlist)
    {
        SelectedPlaylist = playlist;
        SelectedGroup = null;
        
        if (playlist != null)
        {
            var playlistWithItems = await _databaseService.GetPlaylistWithItemsAsync(playlist.Id);
            if (playlistWithItems != null)
            {
                var items = playlistWithItems.Items
                    .OrderBy(pi => pi.Order)
                    .Select(pi => pi.MediaItem!)
                    .Where(mi => mi != null)
                    .ToList();
                CurrentMediaItems = new ObservableCollection<SelectableMediaItem>(
                    items.Select(i => new SelectableMediaItem(i)));
            }
        }
        else
        {
            await LoadMediaItemsAsync();
        }
        UpdateSelectionState();
    }
    
    [RelayCommand]
    private async Task AddFiles()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Multiselect = true,
            Filter = CurrentView switch
            {
                "Images" => "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.webp|All Files|*.*",
                "Music" => "Audio Files|*.mp3;*.wav;*.flac;*.m4a;*.wma;*.ogg|All Files|*.*",
                "Videos" => "Video Files|*.mp4;*.avi;*.mkv;*.wmv;*.mov;*.webm|All Files|*.*",
                _ => "All Files|*.*"
            }
        };
        
        if (dialog.ShowDialog() == true)
        {
            IsLoading = true;
            try
            {
                foreach (var file in dialog.FileNames)
                {
                    var item = await _mediaService.CreateMediaItemAsync(file);
                    if (item != null)
                    {
                        item.GroupId = SelectedGroup?.Id;
                        await _databaseService.AddMediaItemAsync(item);
                        CurrentMediaItems.Add(new SelectableMediaItem(item));
                    }
                }
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
    
    [RelayCommand]
    private async Task AddFolder()
    {
        var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "Select a folder to import media from"
        };
        
        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            IsLoading = true;
            try
            {
                var mediaType = CurrentView switch
                {
                    "Images" => MediaType.Image,
                    "Music" => MediaType.Music,
                    "Videos" => MediaType.Video,
                    _ => (MediaType?)null
                };
                
                var items = await _mediaService.ScanFolderAsync(dialog.SelectedPath, mediaType);
                foreach (var item in items)
                {
                    item.GroupId = SelectedGroup?.Id;
                    await _databaseService.AddMediaItemAsync(item);
                    CurrentMediaItems.Add(new SelectableMediaItem(item));
                }
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

    [RelayCommand]
    private async Task AddFilesToGroup(MediaGroup group)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Multiselect = true,
            Filter = group.MediaType switch
            {
                MediaType.Image => "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.webp|All Files|*.*",
                MediaType.Music => "Audio Files|*.mp3;*.wav;*.flac;*.m4a;*.wma;*.ogg|All Files|*.*",
                MediaType.Video => "Video Files|*.mp4;*.avi;*.mkv;*.wmv;*.mov;*.webm|All Files|*.*",
                _ => "All Files|*.*"
            }
        };
        
        if (dialog.ShowDialog() == true)
        {
            IsLoading = true;
            try
            {
                foreach (var file in dialog.FileNames)
                {
                    var item = await _mediaService.CreateMediaItemAsync(file);
                    if (item != null)
                    {
                        item.GroupId = group.Id;
                        await _databaseService.AddMediaItemAsync(item);
                        
                        if (SelectedGroup?.Id == group.Id)
                        {
                            CurrentMediaItems.Add(new SelectableMediaItem(item));
                        }
                    }
                }
            }
            finally
            {
                IsLoading = false;
                UpdateSelectionState();
            }
        }
    }
    
    [RelayCommand]
    private async Task AddFolderToGroup(MediaGroup group)
    {
        var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "Select a folder to import media from"
        };
        
        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            IsLoading = true;
            try
            {
                var items = await _mediaService.ScanFolderAsync(dialog.SelectedPath, group.MediaType);
                foreach (var item in items)
                {
                    item.GroupId = group.Id;
                    await _databaseService.AddMediaItemAsync(item);
                    
                    if (SelectedGroup?.Id == group.Id)
                    {
                        CurrentMediaItems.Add(new SelectableMediaItem(item));
                    }
                }
            }
            finally
            {
                IsLoading = false;
                UpdateSelectionState();
            }
        }
    }
    
    [RelayCommand]
    private async Task CreateGroup()
    {
        var mediaType = CurrentView switch
        {
            "Images" => MediaType.Image,
            "Music" => MediaType.Music,
            "Videos" => MediaType.Video,
            _ => MediaType.Image
        };
        
        var dialog = new Views.InputDialog("Create New Group", "Enter group name:");
        if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.InputText))
        {
            var group = new MediaGroup
            {
                Name = dialog.InputText,
                MediaType = mediaType,
                ParentId = SelectedGroup?.Id
            };
            
            await _databaseService.AddMediaGroupAsync(group);
            
            switch (mediaType)
            {
                case MediaType.Image:
                    ImageGroups.Add(group);
                    break;
                case MediaType.Music:
                    MusicGroups.Add(group);
                    break;
                case MediaType.Video:
                    VideoGroups.Add(group);
                    break;
            }
        }
    }

    [RelayCommand]
    private async Task CreateSubGroup(MediaGroup parentGroup)
    {
        var dialog = new Views.InputDialog("Create Sub Group", "Enter group name:");
        if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.InputText))
        {
            var group = new MediaGroup
            {
                Name = dialog.InputText,
                MediaType = parentGroup.MediaType,
                ParentId = parentGroup.Id
            };
            
            await _databaseService.AddMediaGroupAsync(group);
            
            if (SelectedGroup?.Id == parentGroup.Id)
            {
                CurrentGroups.Add(group);
            }
        }
    }

    [RelayCommand]
    private async Task RenameGroup(MediaGroup group)
    {
        var dialog = new Views.InputDialog("Rename Group", "Enter new group name:");
        dialog.InputText = group.Name;
        if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.InputText))
        {
            var newName = dialog.InputText.Trim();
            if (newName == group.Name) return;
            
            group.Name = newName;
            await _databaseService.UpdateMediaGroupAsync(group);
            RefreshGroupName(group);
        }
    }
    
    [RelayCommand]
    private async Task CreatePlaylist()
    {
        var mediaType = CurrentView switch
        {
            "Music" => MediaType.Music,
            "Videos" => MediaType.Video,
            _ => (MediaType?)null
        };
        
        if (mediaType == null) return;
        
        var dialog = new Views.InputDialog("Create New Playlist", "Enter playlist name:");
        if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.InputText))
        {
            var playlist = new Playlist
            {
                Name = dialog.InputText,
                MediaType = mediaType.Value
            };
            
            await _databaseService.AddPlaylistAsync(playlist);
            
            if (mediaType == MediaType.Music)
                MusicPlaylists.Add(playlist);
            else
                VideoPlaylists.Add(playlist);
        }
    }
    
    [RelayCommand]
    private async Task DeleteGroup(MediaGroup group)
    {
        var dialog = new Views.ConfirmDialog(
            "Delete Group",
            $"Are you sure you want to delete the group '{group.Name}'?",
            "Items will be moved to the parent group or ungrouped if no parent.");
        if (dialog.ShowDialog() == true)
        {
            await _databaseService.DeleteMediaGroupAsync(group.Id);
            
            switch (group.MediaType)
            {
                case MediaType.Image:
                    ImageGroups.Remove(group);
                    break;
                case MediaType.Music:
                    MusicGroups.Remove(group);
                    break;
                case MediaType.Video:
                    VideoGroups.Remove(group);
                    break;
            }
            
            if (SelectedGroup?.Id == group.Id)
            {
                SelectedGroup = null;
                await LoadMediaItemsAsync();
            }
            else
            {
                CurrentGroups.Remove(group);
            }
        }
    }

    private void RefreshGroupName(MediaGroup group)
    {
        RefreshGroupInCollection(ImageGroups, group);
        RefreshGroupInCollection(MusicGroups, group);
        RefreshGroupInCollection(VideoGroups, group);
        RefreshGroupInCollection(CurrentGroups, group);
        RefreshGroupInCollection(BreadcrumbGroups, group);
    }

    private static void RefreshGroupInCollection(ObservableCollection<MediaGroup> collection, MediaGroup group)
    {
        var index = collection.ToList().FindIndex(g => g.Id == group.Id);
        if (index >= 0)
        {
            collection.RemoveAt(index);
            collection.Insert(index, group);
        }
    }
    
    [RelayCommand]
    private async Task DeletePlaylist(Playlist playlist)
    {
        var result = System.Windows.MessageBox.Show(
            $"Are you sure you want to delete the playlist '{playlist.Name}'?",
            "Delete Playlist",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question);
            
        if (result == System.Windows.MessageBoxResult.Yes)
        {
            await _databaseService.DeletePlaylistAsync(playlist.Id);
            
            if (playlist.MediaType == MediaType.Music)
                MusicPlaylists.Remove(playlist);
            else
                VideoPlaylists.Remove(playlist);
                
            if (SelectedPlaylist?.Id == playlist.Id)
            {
                SelectedPlaylist = null;
                await LoadMediaItemsAsync();
            }
        }
    }
    
    [RelayCommand]
    private async Task DeleteMediaItem(SelectableMediaItem selectableItem)
    {
        var item = selectableItem.Item;
        var result = System.Windows.MessageBox.Show(
            $"Are you sure you want to remove '{item.Name}' from the library?",
            "Remove Item",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question);
            
        if (result == System.Windows.MessageBoxResult.Yes)
        {
            await _databaseService.DeleteMediaItemAsync(item.Id);
            CurrentMediaItems.Remove(selectableItem);
            UpdateSelectionState();
        }
    }
    
    [RelayCommand]
    private async Task DeleteSelectedItems()
    {
        var selectedItems = CurrentMediaItems.Where(i => i.IsSelected).ToList();
        if (selectedItems.Count == 0) return;
        
        var result = System.Windows.MessageBox.Show(
            $"Are you sure you want to remove {selectedItems.Count} item(s) from the library?",
            "Remove Items",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question);
            
        if (result == System.Windows.MessageBoxResult.Yes)
        {
            IsLoading = true;
            try
            {
                foreach (var selectableItem in selectedItems)
                {
                    await _databaseService.DeleteMediaItemAsync(selectableItem.Item.Id);
                    CurrentMediaItems.Remove(selectableItem);
                }
            }
            finally
            {
                IsLoading = false;
                UpdateSelectionState();
            }
        }
    }
    
    [RelayCommand]
    private async Task MoveToGroup(SelectableMediaItem selectableItem)
    {
        var item = selectableItem.Item;
        var groups = GetCurrentGroups();
        
        var dialog = new Views.GroupSelectDialog(groups.ToList(), item.GroupId);
        if (dialog.ShowDialog() == true)
        {
            item.GroupId = dialog.SelectedGroupId;
            await _databaseService.UpdateMediaItemAsync(item);
            
            // Remove from current view if moved to different group
            if (SelectedGroup?.Id != dialog.SelectedGroupId)
            {
                CurrentMediaItems.Remove(selectableItem);
            }
            UpdateSelectionState();
        }
    }
    
    [RelayCommand]
    private async Task MoveSelectedToGroup()
    {
        var selectedItems = CurrentMediaItems.Where(i => i.IsSelected).ToList();
        if (selectedItems.Count == 0) return;
        
        var groups = GetCurrentGroups();
        var dialog = new Views.GroupSelectDialog(groups.ToList(), SelectedGroup?.Id);
        
        if (dialog.ShowDialog() == true)
        {
            IsLoading = true;
            try
            {
                foreach (var selectableItem in selectedItems)
                {
                    selectableItem.Item.GroupId = dialog.SelectedGroupId;
                    await _databaseService.UpdateMediaItemAsync(selectableItem.Item);
                    
                    // Remove from current view if moved to different group
                    if (SelectedGroup?.Id != dialog.SelectedGroupId)
                    {
                        CurrentMediaItems.Remove(selectableItem);
                    }
                }
            }
            finally
            {
                IsLoading = false;
                UpdateSelectionState();
            }
        }
    }
    
    private ObservableCollection<MediaGroup> GetCurrentGroups()
    {
        return CurrentView switch
        {
            "Images" => ImageGroups,
            "Music" => MusicGroups,
            "Videos" => VideoGroups,
            _ => ImageGroups
        };
    }
    
    [RelayCommand]
    private async Task AddToPlaylist(SelectableMediaItem selectableItem)
    {
        var item = selectableItem.Item;
        var playlists = item.MediaType == MediaType.Music ? MusicPlaylists : VideoPlaylists;
        
        if (playlists.Count == 0)
        {
            System.Windows.MessageBox.Show("No playlists available. Create a playlist first.", "Add to Playlist");
            return;
        }
        
        var dialog = new Views.PlaylistSelectDialog(playlists.ToList());
        if (dialog.ShowDialog() == true && dialog.SelectedPlaylist != null)
        {
            await _databaseService.AddToPlaylistAsync(dialog.SelectedPlaylist.Id, item.Id);
            System.Windows.MessageBox.Show($"Added '{item.Name}' to playlist '{dialog.SelectedPlaylist.Name}'.", "Added to Playlist");
        }
    }
    
    [RelayCommand]
    private void PlayMedia(SelectableMediaItem selectableItem)
    {
        var item = selectableItem.Item;
        if (item.MediaType == MediaType.Music)
        {
            _playbackService.Play(item);
        }
        else if (item.MediaType == MediaType.Video)
        {
            var videoWindow = new Views.VideoPlayerWindow(item.FilePath);
            videoWindow.Show();
        }
        else if (item.MediaType == MediaType.Image)
        {
            var imageWindow = new Views.ImageViewerWindow(item.FilePath);
            imageWindow.Show();
        }
    }
    
    [RelayCommand]
    private void StartSlideshow()
    {
        var images = CurrentMediaItems
            .Where(m => m.MediaType == MediaType.Image)
            .Select(m => m.Item)
            .ToList();
            
        if (images.Count > 0)
        {
            var slideshowWindow = new Views.SlideshowWindow(images);
            slideshowWindow.Show();
        }
    }
    
    [RelayCommand]
    private void TogglePlayPause()
    {
        if (_playbackService.State == PlaybackState.Playing)
            _playbackService.Pause();
        else if (_playbackService.State == PlaybackState.Paused)
            _playbackService.Resume();
    }
    
    [RelayCommand]
    private void Stop()
    {
        _playbackService.Stop();
    }
    
    [RelayCommand]
    private void Previous()
    {
        var currentItem = CurrentMediaItems.FirstOrDefault(i => i.Item == _playbackService.CurrentMedia);
        if (currentItem != null)
        {
            var currentIndex = CurrentMediaItems.IndexOf(currentItem);
            if (currentIndex > 0)
            {
                var prevItem = CurrentMediaItems[currentIndex - 1];
                if (prevItem.MediaType == MediaType.Music)
                    _playbackService.Play(prevItem.Item);
            }
        }
    }
    
    [RelayCommand]
    private void Next()
    {
        PlayNextTrack();
    }
    
    private void PlayNextTrack()
    {
        if (_playbackService.CurrentMedia == null) return;
        
        var musicItems = CurrentMediaItems
            .Where(m => m.MediaType == MediaType.Music)
            .Select(m => m.Item)
            .ToList();
        
        if (musicItems.Count == 0) return;
        
        if (_playbackService.RepeatMode == RepeatMode.One)
        {
            _playbackService.Play(_playbackService.CurrentMedia);
            return;
        }
        
        int nextIndex;
        if (_playbackService.IsShuffle)
        {
            var random = new Random();
            nextIndex = random.Next(musicItems.Count);
        }
        else
        {
            var currentMusicIndex = musicItems.IndexOf(_playbackService.CurrentMedia);
            nextIndex = currentMusicIndex + 1;
            
            if (nextIndex >= musicItems.Count)
            {
                if (_playbackService.RepeatMode == RepeatMode.All)
                    nextIndex = 0;
                else
                    return;
            }
        }
        
        _playbackService.Play(musicItems[nextIndex]);
    }
    
    [RelayCommand]
    private void ToggleRepeat()
    {
        _playbackService.RepeatMode = _playbackService.RepeatMode switch
        {
            RepeatMode.None => RepeatMode.All,
            RepeatMode.All => RepeatMode.One,
            RepeatMode.One => RepeatMode.None,
            _ => RepeatMode.None
        };
    }
    
    [RelayCommand]
    private void ToggleShuffle()
    {
        _playbackService.IsShuffle = !_playbackService.IsShuffle;
    }
    
    private void OnPlaybackEnded(object? sender, EventArgs e)
    {
        PlayNextTrack();
    }
    
    public void SeekTo(double seconds)
    {
        _playbackService.Seek(TimeSpan.FromSeconds(seconds));
    }

    private async Task BuildBreadcrumbAsync(MediaGroup group)
    {
        var stack = new Stack<MediaGroup>();
        var current = group;
        while (current != null)
        {
            stack.Push(current);
            if (current.ParentId == null)
                break;
            current = await _databaseService.GetMediaGroupAsync(current.ParentId.Value);
        }

        BreadcrumbGroups = new ObservableCollection<MediaGroup>(stack);
    }
}
