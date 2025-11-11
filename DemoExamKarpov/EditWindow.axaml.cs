using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using DemoExamKarpov.Models;
using MsBox.Avalonia;
using System.Linq;

namespace DemoExamKarpov;

public partial class EditWindow : Window
{
    private readonly int _currentUserId;

    public EditWindow()
    {
        InitializeComponent();
    }


    public EditWindow(int currentUserId)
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

    private async void EditUser_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var context = new Db506Context();

        

        var idText = IdBox.Text;

        int.TryParse(idText, out int userId);

        //находим измененного юзера
        var editUser = context.Users.FirstOrDefault(x => x.UserId == userId);


        
        if (editUser != null)
        {
            editUser.UserName = NameBox.Text;
            editUser.Password = PasswordBox.Text;
            editUser.Inn = INNBox.Text;
            editUser.Addres = AdresBox.Text;
            editUser.Phone = PhoneBox.Text;


            var newLogin = context.Users.FirstOrDefault(x => x.UserName == editUser.UserName);

            if (newLogin != null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Юзер с таким же логином уже есть", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                error.ShowAsync();
            }

            else 
            { 
                context.SaveChanges();
            var accept = MessageBoxManager.GetMessageBoxStandard("Успех", "Пользователь изменен", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            accept.ShowAsync(); 
            }

        }

    }
}