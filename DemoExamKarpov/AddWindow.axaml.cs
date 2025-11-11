using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using DemoExamKarpov.Models;
using MsBox.Avalonia;
using System.Linq;

namespace DemoExamKarpov;

public partial class AddWindow : Window
{
    private readonly int _currentUserId;
    public AddWindow()
    {
        InitializeComponent();
    }

    public AddWindow(int currentUserId)
    {
        InitializeComponent();
        _currentUserId = currentUserId;
    }

    private void BackButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var adminPanel = new AdministationWindow(_currentUserId);
        adminPanel.Show();
        this.Close();
    }

    private async void AddUser_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var context = new Db506Context();

        

        var newUser = new User
        {
           UserName = NameBox.Text,
           Inn = INNBox.Text,
           RoleId = 3,
           Addres = AdresBox.Text,
           Phone = PhoneBox.Text,
           Password = PasswordBox.Text,
           Salesman = false,
           Buyer = true,
           Blocked = false
        };

        var falseUser = context.Users.FirstOrDefault(x => x.UserName == newUser.UserName);


        if (falseUser != null) 
        {
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Юзер с таким же логином уже есть", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            error.ShowAsync();
        }

        else
        {
            context.Add(newUser);
            await context.SaveChangesAsync();
            var accept = MessageBoxManager.GetMessageBoxStandard("Успех", "Пользователь создан", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            accept.ShowAsync();
        }


        
        } 

}