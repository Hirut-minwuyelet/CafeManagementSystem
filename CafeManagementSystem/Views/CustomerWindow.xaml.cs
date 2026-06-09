using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CafeManagementSystem.Models;
using CafeManagementSystem.ViewModels;

namespace CafeManagementSystem.Views
{
    public partial class CustomerWindow : Window
    {
        private readonly CustomerViewModel viewModel;

        public CustomerWindow()
        {
            InitializeComponent();

            viewModel = new CustomerViewModel();
            DataContext = viewModel;
        }

        private void ProductCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is Product product)
            {
                viewModel.SelectedProduct = product;

                
            }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();

            this.Close();
        }
    }
}
