using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using CafeManagementSystem.Helpers;
using CafeManagementSystem.Models;
using CafeManagementSystem.Enums;

namespace CafeManagementSystem.Services
{
    public class UserService
    {
        public List<User> GetUsers()
        {
            List<User> users = new List<User>();

            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM [Users]";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string roleText = reader["role"].ToString() ?? "Cashier";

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
                            user.Address = reader["address"].ToString() ?? string.Empty;
                            user.Role = Enum.Parse<UserRole>(roleText);
                            user.Status = reader["status"].ToString() ?? string.Empty;
                            user.CreatedAt = Convert.ToDateTime(reader["created_at"]);

                            users.Add(user);
                        }
                    }
                }
            }

            return users;
        }

        public void InsertUser(User user)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO [Users]
                    ([username], [password], [full_name], [email], [phone], [address], [role], [status])
                    VALUES
                    (@username, @password, @fullName, @email, @phone, @address, @role, @status)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", user.Username);
                    command.Parameters.AddWithValue("@password", PasswordHelper.HashPassword(user.Password));
                    command.Parameters.AddWithValue("@fullName", user.FullName);
                    command.Parameters.AddWithValue("@email", user.Email);
                    command.Parameters.AddWithValue("@phone", user.Phone);
                    command.Parameters.AddWithValue("@address", user.Address);
                    command.Parameters.AddWithValue("@role", user.Role.ToString());
                    command.Parameters.AddWithValue("@status", user.Status);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateUser(User user)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE [Users]
                    SET [username] = @username,
                        [password] = @password,
                        [full_name] = @fullName,
                        [email] = @email,
                        [phone] = @phone,
                        [address] = @address,
                        [role] = @role,
                        [status] = @status
                    WHERE [user_id] = @userId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", user.UserId);
                    command.Parameters.AddWithValue("@username", user.Username);
                    command.Parameters.AddWithValue("@password", PasswordHelper.HashPassword(user.Password));
                    command.Parameters.AddWithValue("@fullName", user.FullName);
                    command.Parameters.AddWithValue("@email", user.Email);
                    command.Parameters.AddWithValue("@phone", user.Phone);
                    command.Parameters.AddWithValue("@address", user.Address);
                    command.Parameters.AddWithValue("@role", user.Role.ToString());
                    command.Parameters.AddWithValue("@status", user.Status);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteUser(int userId)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM [Users] WHERE [user_id] = @userId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}