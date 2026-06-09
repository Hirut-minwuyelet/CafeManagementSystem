using System;
using System.Windows.Controls;
using CafeManagementSystem.ViewModels;

namespace CafeManagementSystem.Views.AdminPages
{
    public partial class SalesReportsPage : Page
    {
        public SalesReportsPage()
        {
            InitializeComponent();

            DataContext = new SalesReportsViewModel();
        }
    }
}