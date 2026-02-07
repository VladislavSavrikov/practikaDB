using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using hockeyСlub.Models;
using Microsoft.EntityFrameworkCore;

namespace hockeyСlub
{
    public partial class ContractsPage : UserControl
    {
        private HockeyclubbbContext _context;
        private Contract _selectedContract;

        public ContractsPage(HockeyclubbbContext context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _context.Contracts
                    .Include(c => c.Person)
                    .Load();

                contractsGrid.ItemsSource = _context.Contracts.Local.ToObservableCollection();

                _context.Persons.Load();
                cmbPersons.ItemsSource = _context.Persons.Local.ToList();
                cmbPersons.DisplayMemberPath = "FirstName";
                cmbPersons.SelectedValuePath = "PersonId";
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void contractsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedContract = contractsGrid.SelectedItem as Contract;
            if (_selectedContract != null)
            {
                cmbPersons.SelectedValue = _selectedContract.PersonId;

                dpStartDate.SelectedDate = _selectedContract.StartDate.ToDateTime(TimeOnly.MinValue);
                dpEndDate.SelectedDate = _selectedContract.EndDate.ToDateTime(TimeOnly.MinValue);

                txtSalary.Text = _selectedContract.Salary.ToString();
                txtContractType.Text = _selectedContract.ContractType;
                txtAgent.Text = _selectedContract.AgentName;
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var contract = new Contract
                {
                    PersonId = (int)cmbPersons.SelectedValue,

                    StartDate = DateOnly.FromDateTime(dpStartDate.SelectedDate.Value),
                    EndDate = DateOnly.FromDateTime(dpEndDate.SelectedDate.Value),

                    Salary = decimal.Parse(txtSalary.Text),
                    ContractType = txtContractType.Text,
                    AgentName = txtAgent.Text,
                    Notes = ""
                };

                _context.Contracts.Add(contract);
                _context.SaveChanges();
                LoadData();
                ClearForm();
                ShowMessage("Контракт добавлен", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка добавления: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedContract == null || !ValidateInput()) return;

            try
            {
                _selectedContract.PersonId = (int)cmbPersons.SelectedValue;

                _selectedContract.StartDate = DateOnly.FromDateTime(dpStartDate.SelectedDate.Value);
                _selectedContract.EndDate = DateOnly.FromDateTime(dpEndDate.SelectedDate.Value);

                _selectedContract.Salary = decimal.Parse(txtSalary.Text);
                _selectedContract.ContractType = txtContractType.Text;
                _selectedContract.AgentName = txtAgent.Text;

                _context.SaveChanges();
                LoadData();
                ShowMessage("Контракт обновлен", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка обновления: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedContract == null) return;

            var result = MessageBox.Show($"Удалить контракт?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Contracts.Remove(_selectedContract);
                    _context.SaveChanges();
                    LoadData();
                    ClearForm();
                    ShowMessage("Контракт удален", false);
                }
                catch (Exception ex)
                {
                    ShowMessage($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private bool ValidateInput()
        {
            if (cmbPersons.SelectedItem == null)
            {
                ShowMessage("Выберите сотрудника");
                return false;
            }

            if (!dpStartDate.SelectedDate.HasValue)
            {
                ShowMessage("Выберите дату начала");
                return false;
            }

            if (!dpEndDate.SelectedDate.HasValue)
            {
                ShowMessage("Выберите дату окончания");
                return false;
            }

            var startDate = DateOnly.FromDateTime(dpStartDate.SelectedDate.Value);
            var endDate = DateOnly.FromDateTime(dpEndDate.SelectedDate.Value);

            if (endDate <= startDate)
            {
                ShowMessage("Дата окончания должна быть позже даты начала");
                return false;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary) || salary <= 0)
            {
                ShowMessage("Введите корректную зарплату (положительное число)");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContractType.Text))
            {
                ShowMessage("Введите тип контракта");
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            cmbPersons.SelectedIndex = -1;
            dpStartDate.SelectedDate = null;
            dpEndDate.SelectedDate = null;
            txtSalary.Text = "";
            txtContractType.Text = "";
            txtAgent.Text = "";
            _selectedContract = null;
        }

        private void ShowMessage(string message, bool isError = true)
        {
            lblMessage.Text = message;
            lblMessage.Foreground = isError ? System.Windows.Media.Brushes.Red : System.Windows.Media.Brushes.Green;
        }
    }
}