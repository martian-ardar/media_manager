# Media Manager

A modern media management application for Windows 10/11 built with WPF and .NET 8.

## Features

### Image Management
- Import images from files or folders
- Organize images into groups (folders)
- View images in a thumbnail grid
- **Slideshow playback** with customizable intervals (2s, 3s, 5s, 10s)
- Fade transitions between images

### Music Player
- Import music files (MP3, WAV, FLAC, M4A, WMA, OGG)
- Create and manage playlists
- Organize music into groups
- Playback controls (Play/Pause, Previous, Next)
- Shuffle and Repeat modes (None, One, All)
- Volume control and progress seek

### Video Player
- Import video files (MP4, AVI, MKV, WMV, MOV, WebM)
- Create and manage video playlists
- Organize videos into groups
- Full playback controls
- Fullscreen mode (press F or double-click)
- Keyboard shortcuts for quick navigation

## User Interface

The application features a modern dark theme inspired by Spotify and VLC:

- **Left Sidebar**: Navigation between Images, Music, and Videos sections, with groups and playlists
- **Main Content Area**: Thumbnail grid display of media items
- **Bottom Playback Bar**: Audio playback controls (visible when playing music)

## Keyboard Shortcuts

### Slideshow Window
- **Left Arrow**: Previous image
- **Right Arrow**: Next image
- **Space**: Play/Pause slideshow
- **Escape**: Exit slideshow

### Video Player
- **Space**: Play/Pause
- **F**: Toggle fullscreen
- **Left Arrow**: Seek backward 5 seconds
- **Right Arrow**: Seek forward 5 seconds
- **Up Arrow**: Increase volume
- **Down Arrow**: Decrease volume
- **Escape**: Exit fullscreen or close player

### Image Viewer
- **Escape**: Close viewer

## Getting Started

1. Launch the application
2. Click "Add Files" or "Add Folder" to import media
3. Create groups to organize your media
4. For music and videos, create playlists
5. Double-click any item to play/view it

## Data Storage

The application stores its database in:
```
%LOCALAPPDATA%\MediaManager\media.db
```

## Requirements

- Windows 10 or Windows 11
- .NET 8.0 Runtime

## Building from Source

```bash
cd MediaManager
dotnet build
dotnet run
```

## Publish

```bash
cd MediaManager
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
```

## Technologies Used

- .NET 8.0
- WPF (Windows Presentation Foundation)
- Entity Framework Core with SQLite
- NAudio for audio playback
- TagLibSharp for media metadata
- CommunityToolkit.Mvvm for MVVM pattern

