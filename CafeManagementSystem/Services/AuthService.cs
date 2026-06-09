using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using CafeManagementSystem.Helpers;
using CafeManagementSystem.Models;
using CafeManagementSystem.Enums;

namespace CafeManagementSystem.Services
{
    public class AuthService
    {
        public User? Login(string username, string password)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();
                string hashedPassword = PasswordHelper.HashPassword(password);
                string query = @"
                    SELECT *
                    FROM [Users]
                    WHERE [username] = @username
                    AND [password] = @password
                    AND [status] = 'Active'
                    AND ([role] = 'Admin' OR [role] = 'Cashier')";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", hashedPassword);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string roleText = reader["role"].ToString() ?? string.Empty;

                            User user;

                            if (roleText == "Admin")
                            {
                                user = new Admin();
                            }
                            else
                            {
                                user = new Cashier();
                            }

                            user.UserId = Convert.ToInt32(reader["user_id"]);
                            user.Username = reader["username"].ToString() ?? string.Empty;
                            user.Password = reader["password"].ToString() ?? string.Empty;
                            user.FullName = reader["full_name"].ToString() ?? string.Empty;
                            user.Email = reader["email"].ToString() ?? string.Empty;
                            user.Phone = reader["phone"].ToString() ?? string.Empty;
                            user.Status = reader["status"].ToString() ?? string.Empty;
                            user.CreatedAt = Convert.ToDateTime(reader["created_at"]);
                            user.Role = Enum.Parse<UserRole>(roleText);

                            return user;
                        }
                    }
                }
            }

            return null;
        }

        public Customer ContinueAsCustomer()
        {
            Customer customer = new Customer();

            customer.UserId = 0;
            customer.Username = "Guest";
            customer.Password = string.Empty;
            customer.FullName = "Guest Customer";
            customer.Email = string.Empty;
            customer.Phone = string.Empty;
            customer.Role = UserRole.Customer;
            customer.Status = "Active";
            customer.CreatedAt = DateTime.Now;

            return customer;
        }
    }
}
