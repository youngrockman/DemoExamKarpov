using Avalonia.Controls;
using DemoExamKarpov.Models;
using MsBox.Avalonia;
using System.Linq;

namespace DemoExamKarpov
{
    public partial class AuthorizeWindow : Window
    {
        public AuthorizeWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Close(this);
        }

        private async void Authorize_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var context = new Db506Context();

            var login = LoginBox.Text;
            var password = PasswordBox.Text;

            //Проверяем есть ли пользователь с такими данными
            var user = context.Users.FirstOrDefault(x => x.UserName == login && x.Password == password);

            
            if (user != null) 
            {
                var adminWIndow = new AdministationWindow(user.UserId);
                adminWIndow.Show();
                this.Close();
                var accept = MessageBoxManager.GetMessageBoxStandard("Успех", "Вы успешно авторизовались", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
                accept.ShowAsync();
            }

            else
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Вы ввели неверный логин или пароль", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                error.ShowAsync();
            }

        }
    }
}