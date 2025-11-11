using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using DemoExamKarpov.Models;

namespace DemoExamKarpov;

public partial class AdministationWindow : Window
{
    private readonly int _currentUserId;

    public AdministationWindow()
    {
        InitializeComponent();
    }


    public AdministationWindow(int userId)
    {
        InitializeComponent();
        _currentUserId = userId;
    }

    private void AddButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var addWindow = new AddWindow(_currentUserId);
        addWindow.Show();
        this.Close();
    }

    private void EditClick_Button(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var editWindow = new EditWindow(_currentUserId);
        editWindow.Show(); 
        this.Close();
    }
}