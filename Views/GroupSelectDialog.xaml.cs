using System.Windows;
using MediaManager.Models;

namespace MediaManager.Views;

public class GroupOption
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public partial class GroupSelectDialog : Window
{
    public int? SelectedGroupId { get; private set; }
    public bool HasSelection { get; private set; }
    
    public GroupSelectDialog(List<MediaGroup> groups, int? currentGroupId = null)
    {
        InitializeComponent();
        
        var options = new List<GroupOption>
        {
            new GroupOption { Id = null, Name = "(No Group - Ungrouped)" }
        };
        
        options.AddRange(groups.Where(g => g.Id != currentGroupId).Select(g => new GroupOption 
        { 
            Id = g.Id, 
            Name = g.Name 
        }));
        
        GroupListBox.ItemsSource = options;
        GroupListBox.SelectedIndex = 0;
    }
    
    private void GroupListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (GroupListBox.SelectedItem is GroupOption option)
        {
            SelectedGroupId = option.Id;
            HasSelection = true;
        }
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

