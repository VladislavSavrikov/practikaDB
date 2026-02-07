using hockeyСlub.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;

namespace hockeyСlub
{
    public partial class LoginWindow : Window
    {
        private HockeyclubbbContext _context;

        public LoginWindow()
        {
            InitializeComponent();
            _context = new HockeyclubbbContext();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите логин и пароль";
                return;
            }

            try
            {
                var user = _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Username == username);

                if (user != null && user.PasswordHash == password)
                {
                    OpenMainWindow(user);
                }
                else
                {
                    lblError.Text = "Неверный логин или пароль";
                    lblError.Visibility=Visibility.Visible;
                }

            }
            catch (Exception ex)
            {
                lblError.Text = $"Ошибка подключения к БД: {ex.Message}";
            }
        }

        private void OpenMainWindow(User user)
        {
            MainWindow mainWindow = new MainWindow(user);
            mainWindow.Show();
            this.Close();
        }
    }
}