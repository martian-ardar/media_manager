using System.Windows;

namespace MediaManager.Views;

public partial class InputDialog : Window
{
    public string Message { get; set; }
    public string InputText { get; set; } = string.Empty;
    
    public InputDialog(string title, string message)
    {
        Message = message;
        Title = title;
        InitializeComponent();
        InputTextBox.Focus();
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

