using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CafeManagementSystem.ViewModels;

namespace CafeManagementSystem
{
    public partial class MainWindow : Window
    {
        private readonly LoginViewModel viewModel;

        public MainWindow()
        {
            InitializeComponent();

            viewModel = new LoginViewModel();
            DataContext = viewModel;
        }

        private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
        {
            viewModel.Password = PasswordInput.Password;
        }
    }
}