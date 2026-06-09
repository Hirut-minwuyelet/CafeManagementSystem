using CafeManagementSystem.Helpers;
using Microsoft.Data.SqlClient;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CafeManagementSystem.ViewModels
{
    public class SalesReportsViewModel : INotifyPropertyChanged
    {
        private decimal totalDailyIncome;
        private int completedOrdersCount;
        private int pendingOrdersCount;
        private int totalProductsCount;

        public decimal TotalDailyIncome
        {
            get { return totalDailyIncome; }
            set
            {
                totalDailyIncome = value;
                OnPropertyChanged();
            }
        }

        public int CompletedOrdersCount
        {
            get { return completedOrdersCount; }
            set
            {
                completedOrdersCount = value;
                OnPropertyChanged();
            }
        }

        public int PendingOrdersCount
        {
            get { return pendingOrdersCount; }
            set
            {
                pendingOrdersCount = value;
                OnPropertyChanged();
            }
        }

        public int TotalProductsCount
        {
            get { return totalProductsCount; }
            set
            {
                totalProductsCount = value;
                OnPropertyChanged();
            }
        }

        public SalesReportsViewModel()
        {
            LoadReportData();
        }

        private void LoadReportData()
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                // Total daily income from today's payments
                string incomeQuery = @"
                    SELECT ISNULL(SUM(amount_paid - change_amount), 0)
                    FROM [Payments]
                    WHERE CAST(payment_date AS DATE) = CAST(GETDATE() AS DATE)";

                using (SqlCommand command = new SqlCommand(incomeQuery, connection))
                {
                    TotalDailyIncome = Convert.ToDecimal(command.ExecuteScalar());
                }

                // Completed orders count
                string completedQuery = @"
                    SELECT COUNT(*)
                    FROM [Orders]
                    WHERE [order_status] = 'Completed'";

                using (SqlCommand command = new SqlCommand(completedQuery, connection))
                {
                    CompletedOrdersCount = Convert.ToInt32(command.ExecuteScalar());
                }

                // Pending orders count
                string pendingQuery = @"
                    SELECT COUNT(*)
                    FROM [Orders]
                    WHERE [order_status] = 'Pending' ";

                using (SqlCommand command = new SqlCommand(pendingQuery, connection))
                {
                    PendingOrdersCount = Convert.ToInt32(command.ExecuteScalar());
                }

                // Products count
                string productsQuery = @"
                    SELECT COUNT(*)
                    FROM [Products]";

                using (SqlCommand command = new SqlCommand(productsQuery, connection))
                {
                    TotalProductsCount = Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}