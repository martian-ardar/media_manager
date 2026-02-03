using System.Windows;

namespace MediaManager.Views;

public partial class ConfirmDialog : Window
{
    public string Message { get; set; }
    public string Detail { get; set; }
    
    public ConfirmDialog(string title, string message, string detail = "")
    {
        Title = title;
        Message = message;
        Detail = detail;
        InitializeComponent();
    }
    
    private void OK_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
    
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

