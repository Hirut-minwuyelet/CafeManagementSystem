using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using CafeManagementSystem.Helpers;
using CafeManagementSystem.Interfaces;
using CafeManagementSystem.Models;
using CafeManagementSystem.Enums;

namespace CafeManagementSystem.Services
{
    public class OrderService : IOrderService
    {
        public List<Order> GetOrders()
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM [Orders]";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Order order = new Order();

                            order.OrderId = Convert.ToInt32(reader["order_id"]);
                            order.CustomerName = reader["customer_name"].ToString() ?? string.Empty;
                            order.CustomerPhone = reader["customer_phone"].ToString() ?? string.Empty;

                            if (reader["cashier_id"] != DBNull.Value)
                            {
                                order.CashierId = Convert.ToInt32(reader["cashier_id"]);
                            }

                            order.OrderDate = Convert.ToDateTime(reader["order_date"]);
                            order.TotalAmount = Convert.ToDecimal(reader["total_amount"]);

                            string statusText = reader["order_status"].ToString() ?? "Pending";
                            order.Status = Enum.Parse<OrderStatus>(statusText);

                            orders.Add(order);
                        }
                    }
                }
            }

            return orders;
        }

        public void CreateOrder(Order order)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string orderQuery = @"INSERT INTO [Orders]
    ([customer_name], [customer_phone], [cashier_id], [total_amount], [order_status])
    OUTPUT INSERTED.[order_id]
    VALUES
    (@customerName, @customerPhone, @cashierId, @totalAmount, @orderStatus)";

                    using (SqlCommand command = new SqlCommand(orderQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@customerName", order.CustomerName);
                        command.Parameters.AddWithValue("@customerPhone", order.CustomerPhone);
                        if (order.CashierId == 0)
                        {
                            command.Parameters.AddWithValue("@cashierId", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@cashierId", order.CashierId);
                        }
                        command.Parameters.AddWithValue("@totalAmount", order.TotalAmount);
                        command.Parameters.AddWithValue("@orderStatus", order.Status.ToString());

                        order.OrderId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    foreach (OrderItem item in order.Items)
                    {
                        string itemQuery = @"
                            INSERT INTO [OrderItems]
                            ([order_id], [product_id], [quantity], [unit_price], [sub_total])
                            VALUES
                            (@orderId, @productId, @quantity, @unitPrice, @subTotal)";

                        using (SqlCommand itemCommand = new SqlCommand(itemQuery, connection, transaction))
                        {
                            itemCommand.Parameters.AddWithValue("@orderId", order.OrderId);
                            itemCommand.Parameters.AddWithValue("@productId", item.ProductId);
                            itemCommand.Parameters.AddWithValue("@quantity", item.Quantity);
                            itemCommand.Parameters.AddWithValue("@unitPrice", item.UnitPrice);
                            itemCommand.Parameters.AddWithValue("@subTotal", item.SubTotal);

                            itemCommand.ExecuteNonQuery();
                        }

                        string stockQuery = @"
                            UPDATE [Products]
                            SET [stock_quantity] = [stock_quantity] - @quantity
                            WHERE [product_id] = @productId";

                        using (SqlCommand stockCommand = new SqlCommand(stockQuery, connection, transaction))
                        {
                            stockCommand.Parameters.AddWithValue("@quantity", item.Quantity);
                            stockCommand.Parameters.AddWithValue("@productId", item.ProductId);

                            stockCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void UpdateOrderStatus(int orderId)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE [Orders]
                    SET [order_status] = @status
                    WHERE [order_id] = @orderId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.Parameters.AddWithValue("@status", OrderStatus.Completed.ToString());

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteOrder(int orderId)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM [Orders] WHERE [order_id] = @orderId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderId", orderId);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
