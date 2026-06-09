using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using CafeManagementSystem.Helpers;
using CafeManagementSystem.Interfaces;
using CafeManagementSystem.Models;

namespace CafeManagementSystem.Services
{
    public class ProductService : IProductService
    {
        public List<Product> GetProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM [Products]";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product();

                            product.ProductId = Convert.ToInt32(reader["product_id"]);
                            product.ProductName = reader["product_name"].ToString() ?? string.Empty;
                            product.Category = reader["category"].ToString() ?? string.Empty;
                            product.Price = Convert.ToDecimal(reader["price"]);
                            product.StockQty = Convert.ToInt32(reader["stock_quantity"]);
                            product.Status = reader["status"].ToString() ?? string.Empty;
                            product.CreatedAt = Convert.ToDateTime(reader["created_at"]);

                            products.Add(product);
                        }
                    }
                }
            }

            return products;
        }

        public void InsertProduct(Product product)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO [Products]
                    ([product_name], [category], [price], [stock_quantity], [status])
                    VALUES
                    (@productName, @category, @price, @stockQuantity, @status)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@productName", product.ProductName);
                    command.Parameters.AddWithValue("@category", product.Category);
                    command.Parameters.AddWithValue("@price", product.Price);
                    command.Parameters.AddWithValue("@stockQuantity", product.StockQty);
                    command.Parameters.AddWithValue("@status", product.Status);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProduct(Product product)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE [Products]
                    SET
                        [product_name] = @productName,
                        [category] = @category,
                        [price] = @price,
                        [stock_quantity] = @stockQuantity,
                        [status] = @status
                    WHERE [product_id] = @productId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@productId", product.ProductId);
                    command.Parameters.AddWithValue("@productName", product.ProductName);
                    command.Parameters.AddWithValue("@category", product.Category);
                    command.Parameters.AddWithValue("@price", product.Price);
                    command.Parameters.AddWithValue("@stockQuantity", product.StockQty);
                    command.Parameters.AddWithValue("@status", product.Status);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProduct(int productId)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM [Products] WHERE [product_id] = @productId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@productId", productId);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
