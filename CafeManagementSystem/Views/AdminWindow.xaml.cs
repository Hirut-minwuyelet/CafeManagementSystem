using System.Windows;
using CafeManagementSystem.ViewModels;
using CafeManagementSystem.Views.AdminPages;

namespace CafeManagementSystem.Views
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();

            DataContext = new AdminViewModel();

            AdminFrameScrollViewer.Visibility = Visibility.Collapsed;
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            AdminFrameScrollViewer.Visibility = Visibility.Collapsed;
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            AdminFrameScrollViewer.Visibility = Visibility.Visible;
            AdminContentFrame.Navigate(new ManageUsersPage());
        }
        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            AdminFrameScrollViewer.Visibility = Visibility.Visible;
            AdminContentFrame.Navigate(new SalesReportsPage());
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();

            this.Close();
        }


    }
}