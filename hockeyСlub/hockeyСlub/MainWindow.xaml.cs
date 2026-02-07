using hockeyСlub.Models;
using System.Windows;
using System.Windows.Controls;

namespace hockeyСlub
{
    public partial class MainWindow : Window
    {
        private User _currentUser;
        private HockeyclubbbContext _context;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _context = new HockeyclubbbContext();

            InitializeUserInfo();
            LoadUserRolePages();
        }

        private void InitializeUserInfo()
        {
            txtUserInfo.Text = $"{_currentUser.Username} ({_currentUser.Role?.Name ?? "Роль не определена"})";
            Title = $"Хоккейный клуб Авангард - {_currentUser.Role?.Name}";
        }

        private void LoadUserRolePages()
        {
            string roleName = _currentUser.Role?.Name.ToLower() ?? "";

            switch (roleName)
            {
                case "администратор":
                    AddAdminTabs();
                    break;
                case "тренер":
                    AddCoachTabs();
                    break;
                case "бухгалтер":
                    AddAccountantTabs();
                    break;
                case "менеджер по продажам":
                    AddSalesManagerTabs();
                    break;
                case "руководитель":
                    AddDirectorTabs();
                    break;
                default:
                    AddDefaultTabs();
                    break;
            }
        }

        private void AddAdminTabs()
        {
            // Управление пользователями
            TabItem usersTab = new TabItem
            {
                Header = "Пользователи",
                Content = new UsersPage(_context)
            };
            mainTabControl.Items.Add(usersTab);

            // Управление игроками
            TabItem playersTab = new TabItem
            {
                Header = "Игроки",
                Content = new PlayersPage(_context)
            };
            mainTabControl.Items.Add(playersTab);

            // Управление сотрудниками
            TabItem staffTab = new TabItem
            {
                Header = "Сотрудники",
                Content = new StaffPage(_context)
            };
            mainTabControl.Items.Add(staffTab);
        }

        private void AddCoachTabs()
        {
            TabItem playersTab = new TabItem
            {
                Header = "Игроки",
                Content = new PlayersPage(_context, false) // Только просмотр
            };
            mainTabControl.Items.Add(playersTab);

            TabItem trainingTab = new TabItem
            {
                Header = "Тренировки",
                Content = new TextBlock { Text = "Страница тренировок", Margin = new Thickness(20) }
            };
            mainTabControl.Items.Add(trainingTab);
        }

        private void AddAccountantTabs()
        {
            TabItem contractsTab = new TabItem
            {
                Header = "Контракты",
                Content = new ContractsPage(_context)
            };
            mainTabControl.Items.Add(contractsTab);
        }

        private void AddSalesManagerTabs()
        {
            TabItem salesTab = new TabItem
            {
                Header = "Продажи",
                Content = new TextBlock { Text = "Страница продаж", Margin = new Thickness(20) }
            };
            mainTabControl.Items.Add(salesTab);
        }

        private void AddDirectorTabs()
        {
            TabItem reportsTab = new TabItem
            {
                Header = "Отчеты",
                Content = new TextBlock { Text = "Аналитические отчеты", Margin = new Thickness(20) }
            };
            mainTabControl.Items.Add(reportsTab);
        }

        private void AddDefaultTabs()
        {
            TabItem infoTab = new TabItem
            {
                Header = "Информация",
                Content = new TextBlock { Text = "У вас нет доступа к специальным функциям", Margin = new Thickness(20) }
            };
            mainTabControl.Items.Add(infoTab);
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}