using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using hockeyСlub.Models;
using Microsoft.EntityFrameworkCore;

namespace hockeyСlub
{
    public partial class PlayersPage : UserControl
    {
        private HockeyclubbbContext _context;
        private Player _selectedPlayer;

        public PlayersPage(HockeyclubbbContext context, bool isReadOnly = false)
        {
            InitializeComponent();
            _context = context;

            if (isReadOnly)
            {
                btnAdd.Visibility = Visibility.Collapsed;
                btnUpdate.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
            }

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _context.Players
                    .Include(p => p.Person)
                    .Include(p => p.Team)
                    .Load();

                playersGrid.ItemsSource = _context.Players.Local.ToObservableCollection();

                _context.Teams.Load();
                cmbTeams.ItemsSource = _context.Teams.Local.ToList();
                cmbTeams.DisplayMemberPath = "Name";
                cmbTeams.SelectedValuePath = "TeamId";
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void playersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedPlayer = playersGrid.SelectedItem as Player;
            if (_selectedPlayer != null)
            {
                txtFirstName.Text = _selectedPlayer.Person?.FirstName;
                txtLastName.Text = _selectedPlayer.Person?.LastName;
                txtPosition.Text = _selectedPlayer.Position;
                txtJerseyNumber.Text = _selectedPlayer.JerseyNumber.ToString();
                cmbTeams.SelectedValue = _selectedPlayer.TeamId;
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var person = new Person
                {
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,

                    BirthDate = DateOnly.FromDateTime(DateTime.Now.AddYears(-20)),
                    Citizenship = "Россия",
                    PersonType = "игрок"
                };

                var player = new Player
                {
                    Person = person,
                    Position = txtPosition.Text,
                    JerseyNumber = int.Parse(txtJerseyNumber.Text),
                    TeamId = (int)cmbTeams.SelectedValue,
                    Height = 180.0m,
                    Weight = 80.0m,
                    CurrentStatus = "здоров",
                    TransferValue = 1000000.00m
                };

                _context.Players.Add(player);
                _context.SaveChanges();
                LoadData();
                ClearForm();
                ShowMessage("Игрок добавлен", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка добавления: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPlayer == null || !ValidateInput()) return;

            try
            {
                if (_selectedPlayer.Person != null)
                {
                    _selectedPlayer.Person.FirstName = txtFirstName.Text;
                    _selectedPlayer.Person.LastName = txtLastName.Text;
                }
                _selectedPlayer.Position = txtPosition.Text;
                _selectedPlayer.JerseyNumber = int.Parse(txtJerseyNumber.Text);
                _selectedPlayer.TeamId = (int)cmbTeams.SelectedValue;

                _context.SaveChanges();
                LoadData();
                ShowMessage("Игрок обновлен", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка обновления: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPlayer == null) return;

            var result = MessageBox.Show($"Удалить игрока {_selectedPlayer.Person?.FirstName} {_selectedPlayer.Person?.LastName}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Players.Remove(_selectedPlayer);
                    _context.SaveChanges();
                    LoadData();
                    ClearForm();
                    ShowMessage("Игрок удален", false);
                }
                catch (Exception ex)
                {
                    ShowMessage($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                ShowMessage("Введите имя");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowMessage("Введите фамилию");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                ShowMessage("Введите позицию");
                return false;
            }

            if (!int.TryParse(txtJerseyNumber.Text, out int number) || number <= 0)
            {
                ShowMessage("Введите корректный номер");
                return false;
            }

            if (cmbTeams.SelectedItem == null)
            {
                ShowMessage("Выберите команду");
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtPosition.Text = "";
            txtJerseyNumber.Text = "";
            cmbTeams.SelectedIndex = -1;
            _selectedPlayer = null;
        }

        private void ShowMessage(string message, bool isError = true)
        {
            lblMessage.Text = message;
            lblMessage.Foreground = isError ? System.Windows.Media.Brushes.Red : System.Windows.Media.Brushes.Green;
        }
    }
}