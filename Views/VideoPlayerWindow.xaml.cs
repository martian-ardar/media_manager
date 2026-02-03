using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MouseButtonEventArgs = System.Windows.Input.MouseButtonEventArgs;

namespace MediaManager.Views;

public partial class VideoPlayerWindow : Window
{
    private readonly DispatcherTimer _positionTimer;
    private bool _isDragging;
    private bool _isPlaying;
    private bool _isFullscreen;
    private WindowState _previousWindowState;
    private WindowStyle _previousWindowStyle;
    
    public VideoPlayerWindow(string videoPath)
    {
        InitializeComponent();
        
        _positionTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };
        _positionTimer.Tick += PositionTimer_Tick;
        
        VideoPlayer.Source = new Uri(videoPath);
        VideoPlayer.Volume = VolumeSlider.Value;
        Title = $"Video Player - {System.IO.Path.GetFileName(videoPath)}";
    }
    
    private void VideoPlayer_MediaOpened(object sender, RoutedEventArgs e)
    {
        if (VideoPlayer.NaturalDuration.HasTimeSpan)
        {
            var duration = VideoPlayer.NaturalDuration.TimeSpan;
            ProgressSlider.Maximum = duration.TotalSeconds;
            TotalTimeText.Text = FormatTime(duration);
        }
        
        VideoPlayer.Play();
        _isPlaying = true;
        PlayPauseButton.Content = "\uE769"; // Pause
        _positionTimer.Start();
    }
    
    private void VideoPlayer_MediaEnded(object sender, RoutedEventArgs e)
    {
        VideoPlayer.Stop();
        _isPlaying = false;
        PlayPauseButton.Content = "\uE768"; // Play
        _positionTimer.Stop();
        ProgressSlider.Value = 0;
        CurrentTimeText.Text = "0:00";
    }
    
    private void VideoPlayer_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            ToggleFullscreen();
        }
        else
        {
            TogglePlayPause();
        }
    }
    
    private void PositionTimer_Tick(object? sender, EventArgs e)
    {
        if (!_isDragging && VideoPlayer.NaturalDuration.HasTimeSpan)
        {
            ProgressSlider.Value = VideoPlayer.Position.TotalSeconds;
            CurrentTimeText.Text = FormatTime(VideoPlayer.Position);
        }
    }
    
    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        TogglePlayPause();
    }
    
    private void TogglePlayPause()
    {
        if (_isPlaying)
        {
            VideoPlayer.Pause();
            _isPlaying = false;
            PlayPauseButton.Content = "\uE768"; // Play
            _positionTimer.Stop();
        }
        else
        {
            VideoPlayer.Play();
            _isPlaying = true;
            PlayPauseButton.Content = "\uE769"; // Pause
            _positionTimer.Start();
        }
    }
    
    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        VideoPlayer.Stop();
        _isPlaying = false;
        PlayPauseButton.Content = "\uE768"; // Play
        _positionTimer.Stop();
        ProgressSlider.Value = 0;
        CurrentTimeText.Text = "0:00";
    }
    
    private void ProgressSlider_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _isDragging = true;
    }
    
    private void ProgressSlider_MouseUp(object sender, MouseButtonEventArgs e)
    {
        _isDragging = false;
        VideoPlayer.Position = TimeSpan.FromSeconds(ProgressSlider.Value);
    }
    
    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (VideoPlayer != null)
        {
            VideoPlayer.Volume = e.NewValue;
        }
    }
    
    private void Fullscreen_Click(object sender, RoutedEventArgs e)
    {
        ToggleFullscreen();
    }
    
    private void ToggleFullscreen()
    {
        if (_isFullscreen)
        {
            WindowState = _previousWindowState;
            WindowStyle = _previousWindowStyle;
            _isFullscreen = false;
            FullscreenButton.Content = "\uE740"; // Fullscreen
        }
        else
        {
            _previousWindowState = WindowState;
            _previousWindowStyle = WindowStyle;
            WindowStyle = WindowStyle.None;
            WindowState = WindowState.Maximized;
            _isFullscreen = true;
            FullscreenButton.Content = "\uE73F"; // Exit fullscreen
        }
    }
    
    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                if (_isFullscreen)
                    ToggleFullscreen();
                else
                    Close();
                break;
            case Key.Space:
                TogglePlayPause();
                break;
            case Key.Left:
                VideoPlayer.Position -= TimeSpan.FromSeconds(5);
                break;
            case Key.Right:
                VideoPlayer.Position += TimeSpan.FromSeconds(5);
                break;
            case Key.Up:
                VolumeSlider.Value = Math.Min(1, VolumeSlider.Value + 0.1);
                break;
            case Key.Down:
                VolumeSlider.Value = Math.Max(0, VolumeSlider.Value - 0.1);
                break;
            case Key.F:
                ToggleFullscreen();
                break;
        }
    }
    
    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        _positionTimer.Stop();
        VideoPlayer.Stop();
    }
    
    private static string FormatTime(TimeSpan time)
    {
        if (time.TotalHours >= 1)
            return time.ToString(@"h\:mm\:ss");
        return time.ToString(@"m\:ss");
    }
}

