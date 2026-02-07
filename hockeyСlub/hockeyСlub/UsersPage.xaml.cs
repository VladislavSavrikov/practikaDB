using hockeyСlub.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace hockeyСlub
{
    public partial class UsersPage : UserControl
    {
        private HockeyclubbbContext _context;
        private User _selectedUser;

        public UsersPage(HockeyclubbbContext context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _context.Users.Include(u => u.Role).Load();
                usersGrid.ItemsSource = _context.Users.Local.ToObservableCollection();

                _context.Roles.Load();
                cmbRoles.ItemsSource = _context.Roles.Local.ToList();
                cmbRoles.DisplayMemberPath = "Name";
                cmbRoles.SelectedValuePath = "RoleId";
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void usersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedUser = usersGrid.SelectedItem as User;
            if (_selectedUser != null)
            {
                txtUsername.Text = _selectedUser.Username;
                txtPassword.Text = _selectedUser.PasswordHash;
                cmbRoles.SelectedValue = _selectedUser.RoleId;
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var newUser = new User
                {
                    Username = txtUsername.Text,
                    PasswordHash = txtPassword.Text,
                    Email = $"{txtUsername.Text}@club.ru",
                    RoleId = (int)cmbRoles.SelectedValue
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();
                LoadData();
                ClearForm();
                ShowMessage("Пользователь добавлен", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка добавления: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null || !ValidateInput()) return;

            try
            {
                _selectedUser.Username = txtUsername.Text;
                _selectedUser.PasswordHash = txtPassword.Text;
                _selectedUser.RoleId = (int)cmbRoles.SelectedValue;

                _context.SaveChanges();
                LoadData();
                ShowMessage("Пользователь обновлен", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка обновления: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;

            var result = MessageBox.Show($"Удалить пользователя {_selectedUser.Username}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Users.Remove(_selectedUser);
                    _context.SaveChanges();
                    LoadData();
                    ClearForm();
                    ShowMessage("Пользователь удален", false);
                }
                catch (Exception ex)
                {
                    ShowMessage($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowMessage("Введите логин");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowMessage("Введите пароль");
                return false;
            }

            if (cmbRoles.SelectedItem == null)
            {
                ShowMessage("Выберите роль");
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            cmbRoles.SelectedIndex = -1;
            _selectedUser = null;
        }

        private void ShowMessage(string message, bool isError = true)
        {
            lblMessage.Text = message;
            lblMessage.Foreground = isError ? System.Windows.Media.Brushes.Red : System.Windows.Media.Brushes.Green;
        }
    }
}