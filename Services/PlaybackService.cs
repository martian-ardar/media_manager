using NAudio.Wave;
using CommunityToolkit.Mvvm.ComponentModel;
using MediaManager.Models;

namespace MediaManager.Services;

public enum PlaybackState
{
    Stopped,
    Playing,
    Paused
}

public enum RepeatMode
{
    None,
    One,
    All
}

public partial class PlaybackService : ObservableObject, IDisposable
{
    private WaveOutEvent? _waveOut;
    private AudioFileReader? _audioReader;
    private System.Timers.Timer? _positionTimer;
    
    [ObservableProperty]
    private PlaybackState _state = PlaybackState.Stopped;
    
    [ObservableProperty]
    private TimeSpan _currentPosition;
    
    [ObservableProperty]
    private TimeSpan _duration;
    
    [ObservableProperty]
    private double _volume = 0.7;
    
    [ObservableProperty]
    private RepeatMode _repeatMode = RepeatMode.None;
    
    [ObservableProperty]
    private bool _isShuffle;
    
    [ObservableProperty]
    private MediaItem? _currentMedia;
    
    public event EventHandler? PlaybackEnded;
    
    public PlaybackService()
    {
        _positionTimer = new System.Timers.Timer(100);
        _positionTimer.Elapsed += (s, e) => UpdatePosition();
    }
    
    public void Play(MediaItem media)
    {
        Stop();
        
        try
        {
            CurrentMedia = media;
            _audioReader = new AudioFileReader(media.FilePath);
            _waveOut = new WaveOutEvent();
            _waveOut.Init(_audioReader);
            _waveOut.Volume = (float)Volume;
            _waveOut.PlaybackStopped += OnPlaybackStopped;
            
            Duration = _audioReader.TotalTime;
            _waveOut.Play();
            State = PlaybackState.Playing;
            _positionTimer?.Start();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Playback error: {ex.Message}");
            Stop();
        }
    }
    
    public void Resume()
    {
        if (_waveOut != null && State == PlaybackState.Paused)
        {
            _waveOut.Play();
            State = PlaybackState.Playing;
            _positionTimer?.Start();
        }
    }
    
    public void Pause()
    {
        if (_waveOut != null && State == PlaybackState.Playing)
        {
            _waveOut.Pause();
            State = PlaybackState.Paused;
            _positionTimer?.Stop();
        }
    }
    
    public void Stop()
    {
        _positionTimer?.Stop();
        
        if (_waveOut != null)
        {
            _waveOut.PlaybackStopped -= OnPlaybackStopped;
            _waveOut.Stop();
            _waveOut.Dispose();
            _waveOut = null;
        }
        
        if (_audioReader != null)
        {
            _audioReader.Dispose();
            _audioReader = null;
        }
        
        State = PlaybackState.Stopped;
        CurrentPosition = TimeSpan.Zero;
        Duration = TimeSpan.Zero;
        CurrentMedia = null;
    }
    
    public void Seek(TimeSpan position)
    {
        if (_audioReader != null)
        {
            _audioReader.CurrentTime = position;
            CurrentPosition = position;
        }
    }
    
    partial void OnVolumeChanged(double value)
    {
        if (_waveOut != null)
        {
            _waveOut.Volume = (float)value;
        }
    }
    
    private void UpdatePosition()
    {
        if (_audioReader != null)
        {
            CurrentPosition = _audioReader.CurrentTime;
        }
    }
    
    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        if (_audioReader != null && _audioReader.CurrentTime >= _audioReader.TotalTime - TimeSpan.FromMilliseconds(100))
        {
            System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                PlaybackEnded?.Invoke(this, EventArgs.Empty);
            });
        }
    }
    
    public void Dispose()
    {
        Stop();
        _positionTimer?.Dispose();
    }
}

