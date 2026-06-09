using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CafeManagementSystem.Helpers;
using CafeManagementSystem.Models;
using CafeManagementSystem.Services;
using CafeManagementSystem.Enums;
using CafeManagementSystem.Views;

namespace CafeManagementSystem.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly AuthService authService;

        private string username = string.Empty;
        private string password = string.Empty;
        private string message = string.Empty;

        public string Username
        {
            get { return username; }
            set
            {
                username = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get { return password; }
            set
            {
                password = value;
                OnPropertyChanged();
            }
        }

        public string Message
        {
            get { return message; }
            set
            {
                message = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; set; }

        public ICommand ContinueAsCustomerCommand { get; set; }

        public LoginViewModel()
        {
            authService = new AuthService();

            LoginCommand = new RelayCommand(Login);
            ContinueAsCustomerCommand = new RelayCommand(ContinueAsCustomer);
        }

        private void Login(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                Message = "Please enter username and password.";
                return;
            }

            User? user = authService.Login(Username, Password);

            if (user == null)
            {
                Message = "Invalid username or password.";
                return;
            }

            Message = "Login successful.";

            if (user.Role == UserRole.Admin)
            {
                AdminWindow adminWindow = new AdminWindow();
                adminWindow.Show();

                CloseCurrentWindow(parameter);
            }
            else if (user.Role == UserRole.Cashier)
            {
                CashierWindow cashierWindow = new CashierWindow();
                cashierWindow.Show();

                CloseCurrentWindow(parameter);
            }
        }

        private void ContinueAsCustomer(object? parameter)
        {
            Customer customer = authService.ContinueAsCustomer();

            CustomerWindow customerWindow = new CustomerWindow();
            customerWindow.Show();

            CloseCurrentWindow(parameter);
        }

        private void CloseCurrentWindow(object? parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}