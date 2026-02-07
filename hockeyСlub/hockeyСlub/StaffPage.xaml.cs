using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using hockeyСlub.Models;
using Microsoft.EntityFrameworkCore;

namespace hockeyСlub
{
    public partial class StaffPage : UserControl
    {
        private HockeyclubbbContext _context;
        private Staff _selectedStaff;

        public StaffPage(HockeyclubbbContext context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _context.Staff
                    .Include(s => s.Person)
                    .Include(s => s.Team)
                    .Load();

                staffGrid.ItemsSource = _context.Staff.Local.ToObservableCollection();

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

        private void staffGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedStaff = staffGrid.SelectedItem as Staff;
            if (_selectedStaff != null)
            {
                txtFirstName.Text = _selectedStaff.Person?.FirstName;
                txtLastName.Text = _selectedStaff.Person?.LastName;
                txtPosition.Text = _selectedStaff.Position;
                txtDepartment.Text = _selectedStaff.Department;
                cmbTeams.SelectedValue = _selectedStaff.TeamId;
                chkIsCoach.IsChecked = _selectedStaff.IsCoach;

                dpHireDate.SelectedDate = _selectedStaff.HireDate.ToDateTime(TimeOnly.MinValue);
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

                    BirthDate = DateOnly.FromDateTime(DateTime.Now.AddYears(-30)),
                    Citizenship = "Россия",
                    PersonType = "сотрудник"
                };

                var staff = new Staff
                {
                    Person = person,
                    Position = txtPosition.Text,
                    Department = txtDepartment.Text,
                    TeamId = (int)cmbTeams.SelectedValue,
                    IsCoach = chkIsCoach.IsChecked ?? false,

                    HireDate = DateOnly.FromDateTime(dpHireDate.SelectedDate.Value)
                };

                _context.Staff.Add(staff);
                _context.SaveChanges();
                LoadData();
                ClearForm();
                ShowMessage("Сотрудник добавлен", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка добавления: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStaff == null || !ValidateInput()) return;

            try
            {
                if (_selectedStaff.Person != null)
                {
                    _selectedStaff.Person.FirstName = txtFirstName.Text;
                    _selectedStaff.Person.LastName = txtLastName.Text;
                }
                _selectedStaff.Position = txtPosition.Text;
                _selectedStaff.Department = txtDepartment.Text;
                _selectedStaff.TeamId = (int)cmbTeams.SelectedValue;
                _selectedStaff.IsCoach = chkIsCoach.IsChecked ?? false;

                _selectedStaff.HireDate = DateOnly.FromDateTime(dpHireDate.SelectedDate.Value);

                _context.SaveChanges();
                LoadData();
                ShowMessage("Сотрудник обновлен", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка обновления: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStaff == null) return;

            var result = MessageBox.Show($"Удалить сотрудника {_selectedStaff.Person?.FirstName} {_selectedStaff.Person?.LastName}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Staff.Remove(_selectedStaff);
                    _context.SaveChanges();
                    LoadData();
                    ClearForm();
                    ShowMessage("Сотрудник удален", false);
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
                ShowMessage("Введите должность");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                ShowMessage("Введите отдел");
                return false;
            }

            if (cmbTeams.SelectedItem == null)
            {
                ShowMessage("Выберите команду");
                return false;
            }

            if (!dpHireDate.SelectedDate.HasValue)
            {
                ShowMessage("Выберите дату найма");
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtPosition.Text = "";
            txtDepartment.Text = "";
            cmbTeams.SelectedIndex = -1;
            chkIsCoach.IsChecked = false;
            dpHireDate.SelectedDate = null;
            _selectedStaff = null;
        }

        private void ShowMessage(string message, bool isError = true)
        {
            lblMessage.Text = message;
            lblMessage.Foreground = isError ? System.Windows.Media.Brushes.Red : System.Windows.Media.Brushes.Green;
        }

        private void cmbTeams_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}