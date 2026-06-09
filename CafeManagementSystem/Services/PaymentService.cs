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
    public class PaymentService
    {
        public void InsertPayment(Payment payment)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO [Payments]
                    ([order_id], [amount_paid], [discount], [change_amount], [payment_method])
                    VALUES
                    (@orderId, @amountPaid, @discount, @changeAmount, @paymentMethod)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderId", payment.OrderId);
                    command.Parameters.AddWithValue("@amountPaid", payment.AmountPaid);
                    command.Parameters.AddWithValue("@discount", payment.Discount);
                    command.Parameters.AddWithValue("@changeAmount", payment.ChangeAmount);
                    command.Parameters.AddWithValue("@paymentMethod", payment.PaymentMethod);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void CompletePayment(Payment payment)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string paymentQuery = @"
                        INSERT INTO [Payments]
                        ([order_id], [amount_paid], [discount], [change_amount], [payment_method])
                        VALUES
                        (@orderId, @amountPaid, @discount, @changeAmount, @paymentMethod)";

                    using (SqlCommand paymentCommand = new SqlCommand(paymentQuery, connection, transaction))
                    {
                        paymentCommand.Parameters.AddWithValue("@orderId", payment.OrderId);
                        paymentCommand.Parameters.AddWithValue("@amountPaid", payment.AmountPaid);
                        paymentCommand.Parameters.AddWithValue("@discount", payment.Discount);
                        paymentCommand.Parameters.AddWithValue("@changeAmount", payment.ChangeAmount);
                        paymentCommand.Parameters.AddWithValue("@paymentMethod", payment.PaymentMethod);

                        paymentCommand.ExecuteNonQuery();
                    }

                    string orderQuery = @"
                        UPDATE [Orders]
                        SET [order_status] = @status
                        WHERE [order_id] = @orderId";

                    using (SqlCommand orderCommand = new SqlCommand(orderQuery, connection, transaction))
                    {
                        orderCommand.Parameters.AddWithValue("@status", OrderStatus.Completed.ToString());
                        orderCommand.Parameters.AddWithValue("@orderId", payment.OrderId);

                        orderCommand.ExecuteNonQuery();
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
    }
}
