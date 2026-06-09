using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CafeManagementSystem.Enums;
using CafeManagementSystem.Helpers;
using CafeManagementSystem.Models;
using CafeManagementSystem.Services;

namespace CafeManagementSystem.ViewModels
{
    public class ManageUsersViewModel : INotifyPropertyChanged
    {
        private readonly UserService userService;

        private User? selectedUser;

        private string username = string.Empty;
        private string password = string.Empty;
        private string fullName = string.Empty;
        private string email = string.Empty;
        private string phone = string.Empty;
        private string address = string.Empty;
        private string roleText = "Cashier";
        private string status = "Active";

        public ObservableCollection<User> Users { get; set; }

        public User? SelectedUser
        {
            get { return selectedUser; }
            set
            {
                selectedUser = value;
                OnPropertyChanged();

                if (selectedUser != null)
                {
                    Username = selectedUser.Username;
                    Password = selectedUser.Password;
                    FullName = selectedUser.FullName;
                    Email = selectedUser.Email;
                    Phone = selectedUser.Phone;
                    Address = selectedUser.Address;
                    RoleText = selectedUser.Role.ToString();
                    Status = selectedUser.Status;
                }
            }
        }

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

        public string FullName
        {
            get { return fullName; }
            set
            {
                fullName = value;
                OnPropertyChanged();
            }
        }

        public string Email
        {
            get { return email; }
            set
            {
                email = value;
                OnPropertyChanged();
            }
        }

        public string Phone
        {
            get { return phone; }
            set
            {
                phone = value;
                OnPropertyChanged();
            }
        }

        public string Address
        {
            get { return address; }
            set
            {
                address = value;
                OnPropertyChanged();
            }
        }

        public string RoleText
        {
            get { return roleText; }
            set
            {
                roleText = value;
                OnPropertyChanged();
            }
        }

        public string Status
        {
            get { return status; }
            set
            {
                status = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddUserCommand { get; set; }
        public ICommand UpdateUserCommand { get; set; }
        public ICommand DeleteUserCommand { get; set; }
        public ICommand ClearFormCommand { get; set; }

        public ManageUsersViewModel()
        {
            userService = new UserService();

            Users = new ObservableCollection<User>();

            AddUserCommand = new RelayCommand(AddUser);
            UpdateUserCommand = new RelayCommand(UpdateUser);
            DeleteUserCommand = new RelayCommand(DeleteUser);
            ClearFormCommand = new RelayCommand(ClearForm);

            LoadUsers();
        }

        private void LoadUsers()
        {
            Users.Clear();

            foreach (User user in userService.GetUsers())
            {
                if (user.Role == UserRole.Admin || user.Role == UserRole.Cashier)
                {
                    Users.Add(user);
                }
            }
        }

        private void AddUser(object? parameter)
        {
            if (!ValidateInput())
            {
                return;
            }

            User user;

            if (RoleText == "Admin")
            {
                user = new Admin();
            }
            else
            {
                user = new Cashier();
            }

            user.Username = Username;
            user.Password = Password;
            user.FullName = FullName;
            user.Email = Email;
            user.Phone = Phone;
            user.Address = Address;
            user.Role = Enum.Parse<UserRole>(RoleText);
            user.Status = Status;

            userService.InsertUser(user);

            LoadUsers();
            ClearForm(null);

            MessageBox.Show("User added successfully.");
        }

        private void UpdateUser(object? parameter)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Please select a user to update.");
                return;
            }

            if (!ValidateInput())
            {
                return;
            }

            SelectedUser.Username = Username;
            SelectedUser.Password = Password;
            SelectedUser.FullName = FullName;
            SelectedUser.Email = Email;
            SelectedUser.Phone = Phone;
            SelectedUser.Address = Address;
            SelectedUser.Role = Enum.Parse<UserRole>(RoleText);
            SelectedUser.Status = Status;

            userService.UpdateUser(SelectedUser);

            LoadUsers();
            ClearForm(null);

            MessageBox.Show("User updated successfully.");
        }

        private void DeleteUser(object? parameter)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            userService.DeleteUser(SelectedUser.UserId);

            LoadUsers();
            ClearForm(null);

            MessageBox.Show("User deleted successfully.");
        }

        private void ClearForm(object? parameter)
        {
            SelectedUser = null;

            Username = string.Empty;
            Password = string.Empty;
            FullName = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
            RoleText = "Cashier";
            Status = "Active";
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(FullName))
            {
                MessageBox.Show("Username, password, and full name are required.");
                return false;
            }

            if (RoleText != "Admin" && RoleText != "Cashier")
            {
                MessageBox.Show("Role must be Admin or Cashier.");
                return false;
            }

            return true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}