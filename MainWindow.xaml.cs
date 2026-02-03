using System.Windows;
using System.Windows.Input;
using MediaManager.Models;
using MediaManager.ViewModels;

namespace MediaManager;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private bool _isDragging;
    private System.Windows.Point _dragStartPoint;
    private int _dragStartIndex = -1;
    
    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            ToggleWindowState();
            return;
        }

        DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void Maximize_Click(object sender, RoutedEventArgs e)
    {
        ToggleWindowState();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ToggleWindowState()
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }
    
    private void ImagesNav_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.SwitchViewCommand.Execute("Images");
        ViewTitleButton.Content = "Images";
        SlideshowButton.Visibility = Visibility.Visible;
        CreatePlaylistButton.Visibility = Visibility.Collapsed;
    }
    
    private void MusicNav_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.SwitchViewCommand.Execute("Music");
        ViewTitleButton.Content = "Music";
        SlideshowButton.Visibility = Visibility.Collapsed;
        CreatePlaylistButton.Visibility = Visibility.Visible;
    }
    
    private void VideosNav_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.SwitchViewCommand.Execute("Videos");
        ViewTitleButton.Content = "Videos";
        SlideshowButton.Visibility = Visibility.Collapsed;
        CreatePlaylistButton.Visibility = Visibility.Visible;
    }
    
    private void GroupItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.Tag is MediaGroup group)
        {
            SelectGroup(group);
        }
    }

    private void GroupTile_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.Tag is MediaGroup group)
        {
            SelectGroup(group);
        }
        else if (sender is FrameworkElement menuElement && menuElement.DataContext is MediaGroup menuGroup)
        {
            SelectGroup(menuGroup);
        }
    }
    
    private void PlaylistItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.Tag is Playlist playlist)
        {
            _viewModel.SelectPlaylistCommand.Execute(playlist);
        }
    }

    private void DeleteGroup_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is MediaGroup group)
        {
            _viewModel.DeleteGroupCommand.Execute(group);
        }
    }

    private void GroupImportFiles_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is MediaGroup group)
        {
            _viewModel.AddFilesToGroupCommand.Execute(group);
        }
    }

    private void GroupImportFolder_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is MediaGroup group)
        {
            _viewModel.AddFolderToGroupCommand.Execute(group);
        }
    }

    private void GroupCreateSubGroup_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is MediaGroup group)
        {
            _viewModel.CreateSubGroupCommand.Execute(group);
        }
    }

    private void GroupRename_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is MediaGroup group)
        {
            _viewModel.RenameGroupCommand.Execute(group);
        }
    }
    
    private void AddFiles_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.AddFilesCommand.Execute(null);
    }
    
    private void AddFolder_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.AddFolderCommand.Execute(null);
    }
    
    private void CreateGroup_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.CreateGroupCommand.Execute(null);
    }
    
    private void CreatePlaylist_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.CreatePlaylistCommand.Execute(null);
    }
    
    private void StartSlideshow_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.StartSlideshowCommand.Execute(null);
    }
    
    private void MediaItem_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is SelectableMediaItem item)
        {
            _dragStartPoint = e.GetPosition(this);
            _dragStartIndex = _viewModel.CurrentMediaItems.IndexOf(item);
            
            // Check for double-click to play
            if (e.ClickCount == 2)
            {
                _viewModel.PlayMediaCommand.Execute(item);
                return;
            }
            
            // Single click with modifier keys for selection
            bool isShiftPressed = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
            bool isCtrlPressed = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl) ||
                                 Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt);
            
            if (isShiftPressed || isCtrlPressed)
            {
                _viewModel.HandleItemClick(item, isShiftPressed, isCtrlPressed);
                e.Handled = true;
            }
        }
    }
    
    private void MediaItem_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_isDragging && sender is FrameworkElement element && element.DataContext is SelectableMediaItem item)
        {
            int endIndex = _viewModel.CurrentMediaItems.IndexOf(item);
            _viewModel.HandleRangeSelect(_dragStartIndex, endIndex);
        }
        
        _isDragging = false;
        _dragStartIndex = -1;
    }
    
    private void PlayItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is SelectableMediaItem item)
        {
            _viewModel.PlayMediaCommand.Execute(item);
        }
    }
    
    private void AddToPlaylist_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is SelectableMediaItem item)
        {
            _viewModel.AddToPlaylistCommand.Execute(item);
        }
    }
    
    private void MoveToGroup_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is SelectableMediaItem item)
        {
            _viewModel.MoveToGroupCommand.Execute(item);
        }
    }
    
    private void RemoveItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is SelectableMediaItem item)
        {
            _viewModel.DeleteMediaItemCommand.Execute(item);
        }
    }
    
    private void ItemCheckbox_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is SelectableMediaItem item)
        {
            bool isShiftPressed = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
            bool isCtrlPressed = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl) ||
                                 Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt);
            
            if (isShiftPressed || isCtrlPressed)
            {
                // Handle with modifier keys
                e.Handled = true;
                _viewModel.HandleItemClick(item, isShiftPressed, isCtrlPressed);
            }
            else
            {
                // Normal checkbox behavior - just update selection state
                _viewModel.UpdateSelectionState();
            }
        }
        else
        {
            _viewModel.UpdateSelectionState();
        }
    }
    
    private void SelectAll_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.SelectAllCommand.Execute(null);
    }
    
    private void DeselectAll_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.DeselectAllCommand.Execute(null);
    }
    
    private void MoveSelected_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.MoveSelectedToGroupCommand.Execute(null);
    }
    
    private void DeleteSelected_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.DeleteSelectedItemsCommand.Execute(null);
    }
    
    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.TogglePlayPauseCommand.Execute(null);
    }
    
    private void Previous_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.PreviousCommand.Execute(null);
    }
    
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.NextCommand.Execute(null);
    }
    
    private void ToggleShuffle_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.ToggleShuffleCommand.Execute(null);
    }
    
    private void ToggleRepeat_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.ToggleRepeatCommand.Execute(null);
    }
    
    private void ProgressSlider_MouseUp(object sender, MouseButtonEventArgs e)
    {
        _viewModel.SeekTo(ProgressSlider.Value);
    }

    private void SelectGroup(MediaGroup group)
    {
        _viewModel.SelectGroupCommand.Execute(group);
    }

    private void RootPath_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.SelectGroupCommand.Execute(null);
    }

    private void Breadcrumb_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.Tag is MediaGroup group)
        {
            SelectGroup(group);
        }
    }
    
    protected override void OnClosed(EventArgs e)
    {
        _viewModel.PlaybackService.Dispose();
        base.OnClosed(e);
    }
}
