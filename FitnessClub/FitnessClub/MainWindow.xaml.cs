using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using FitnessClub.Models;
using FitnessClub.Services;

namespace FitnessClub.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadUserInfo();
            GenerateMenu();
            MainFrame.Content = new ClientsView();
        }

        private void LoadUserInfo()
        {
            User user = AuthService.CurrentUser;
            if (user != null)
            {
                txtUserName.Text = user.LastName + " " + user.FirstName;
                txtUserRole.Text = user.RoleName;
                txtAvatarLetter.Text = string.IsNullOrEmpty(user.FirstName) ? "?" : user.FirstName.Substring(0, 1).ToUpper();
                Title = "Fitness Club - " + user.RoleName;
            }
        }

        private void GenerateMenu()
        {
            User user = AuthService.CurrentUser;
            if (user == null) return;

            MenuPanel.Children.Clear();

            switch (user.RoleName)
            {
                case "Администратор":
                    AddMenuItem("👥", "Клиенты", ShowClients);
                    AddMenuItem("🏋️", "Сотрудники", ShowEmployees);
                    AddMenuItem("📊", "Отчеты", ShowReports);
                    break;

                case "Менеджер":
                    AddMenuItem("👥", "Клиенты", ShowClients);
                    AddMenuItem("🎫", "Абонементы", ShowSubscriptions);
                    AddMenuItem("📝", "Посещения", ShowVisits);
                    break;

                case "Тренер":
                    AddMenuItem("👥", "Мои клиенты", ShowMyClients);
                    AddMenuItem("📝", "Отметить посещение", ShowVisits);
                    break;
            }
        }

        private void AddMenuItem(string icon, string title, RoutedEventHandler clickHandler)
        {
            Button btn = new Button();
            btn.Height = 56;
            btn.Margin = new Thickness(0, 0, 0, 8);
            btn.Background = Brushes.Transparent;
            btn.BorderThickness = new Thickness(0);
            btn.Cursor = Cursors.Hand;
            btn.HorizontalContentAlignment = HorizontalAlignment.Left;

            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;

            TextBlock iconBlock = new TextBlock();
            iconBlock.Text = icon;
            iconBlock.FontSize = 20;
            iconBlock.Width = 40;
            iconBlock.VerticalAlignment = VerticalAlignment.Center;

            TextBlock textBlock = new TextBlock();
            textBlock.Text = title;
            textBlock.FontSize = 14;
            textBlock.FontWeight = FontWeights.Medium;
            textBlock.Foreground = new SolidColorBrush(Color.FromRgb(71, 85, 105));
            textBlock.VerticalAlignment = VerticalAlignment.Center;

            sp.Children.Add(iconBlock);
            sp.Children.Add(textBlock);
            btn.Content = sp;
            btn.Click += clickHandler;

            MenuPanel.Children.Add(btn);
        }

        private void ShowClients(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new ClientsView();
        }

        private void ShowEmployees(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Раздел сотрудников в разработке", "Info");
        }

        private void ShowSubscriptions(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new SubscriptionsView();
        }

        private void ShowVisits(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new VisitsView();
        }

        private void ShowReports(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Раздел отчетов в разработке", "Info");
        }

        private void ShowMyClients(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new ClientsView();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            AuthService.Logout();
            this.Close();
        }
    }
}