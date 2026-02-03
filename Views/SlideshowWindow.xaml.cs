using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using MediaManager.Models;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;

namespace MediaManager.Views;

public partial class SlideshowWindow : Window
{
    private readonly List<MediaItem> _images;
    private int _currentIndex;
    private System.Timers.Timer? _slideshowTimer;
    private bool _isPlaying = true;
    private int _intervalSeconds = 3;
    
    public SlideshowWindow(List<MediaItem> images)
    {
        InitializeComponent();
        _images = images;
        _currentIndex = 0;
        
        if (_images.Count > 0)
        {
            ShowImage(_currentIndex);
            StartSlideshow();
        }
    }
    
    private void ShowImage(int index)
    {
        if (index < 0 || index >= _images.Count) return;
        
        var image = _images[index];
        
        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(image.FilePath);
            bitmap.EndInit();
            bitmap.Freeze();
            
            // Fade animation
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(200));
            fadeOut.Completed += (s, e) =>
            {
                CurrentImage.Source = bitmap;
                var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
                CurrentImage.BeginAnimation(OpacityProperty, fadeIn);
            };
            CurrentImage.BeginAnimation(OpacityProperty, fadeOut);
            
            ImageCounter.Text = $"{index + 1} / {_images.Count}";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading image: {ex.Message}");
        }
    }
    
    private void StartSlideshow()
    {
        _slideshowTimer?.Stop();
        _slideshowTimer = new System.Timers.Timer(_intervalSeconds * 1000);
        _slideshowTimer.Elapsed += (s, e) =>
        {
            Dispatcher.Invoke(() =>
            {
                Next();
            });
        };
        _slideshowTimer.Start();
        _isPlaying = true;
        PlayPauseButton.Content = "\uE769"; // Pause
    }
    
    private void StopSlideshow()
    {
        _slideshowTimer?.Stop();
        _isPlaying = false;
        PlayPauseButton.Content = "\uE768"; // Play
    }
    
    private void Next()
    {
        _currentIndex = (_currentIndex + 1) % _images.Count;
        ShowImage(_currentIndex);
    }
    
    private void Previous()
    {
        _currentIndex = (_currentIndex - 1 + _images.Count) % _images.Count;
        ShowImage(_currentIndex);
    }
    
    private void Previous_Click(object sender, RoutedEventArgs e)
    {
        Previous();
        if (_isPlaying) StartSlideshow(); // Reset timer
    }
    
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        Next();
        if (_isPlaying) StartSlideshow(); // Reset timer
    }
    
    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        if (_isPlaying)
            StopSlideshow();
        else
            StartSlideshow();
    }
    
    private void IntervalCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IntervalCombo.SelectedItem is ComboBoxItem item && item.Tag is string tagStr && int.TryParse(tagStr, out int seconds))
        {
            _intervalSeconds = seconds;
            if (_isPlaying)
                StartSlideshow();
        }
    }
    
    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
    
    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                Close();
                break;
            case Key.Left:
                Previous();
                if (_isPlaying) StartSlideshow();
                break;
            case Key.Right:
                Next();
                if (_isPlaying) StartSlideshow();
                break;
            case Key.Space:
                if (_isPlaying)
                    StopSlideshow();
                else
                    StartSlideshow();
                break;
        }
    }
    
    private void Window_MouseMove(object sender, MouseEventArgs e)
    {
        // Show controls on mouse move
        var fadeIn = new DoubleAnimation(ControlsOverlay.Opacity, 1, TimeSpan.FromMilliseconds(200));
        ControlsOverlay.BeginAnimation(OpacityProperty, fadeIn);
    }
    
    protected override void OnClosed(EventArgs e)
    {
        _slideshowTimer?.Stop();
        _slideshowTimer?.Dispose();
        base.OnClosed(e);
    }
}

