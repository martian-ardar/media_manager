using System.Globalization;
using System.Windows;
using System.Windows.Data;
using MediaManager.Models;

namespace MediaManager.Views;

public partial class PlaylistSelectDialog : Window
{
    public Playlist? SelectedPlaylist { get; private set; }
    
    public PlaylistSelectDialog(List<Playlist> playlists)
    {
        InitializeComponent();
        PlaylistListBox.ItemsSource = playlists;
    }
    
    private void PlaylistListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        SelectedPlaylist = PlaylistListBox.SelectedItem as Playlist;
    }
    
    private void OK_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedPlaylist != null)
        {
            DialogResult = true;
            Close();
        }
    }
    
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

public class NullToBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value != null;
    }
    
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

