using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CafeManagementSystem.Helpers;
using CafeManagementSystem.Models;
using CafeManagementSystem.Services;

namespace CafeManagementSystem.ViewModels
{
    public class AdminViewModel : INotifyPropertyChanged
    {
        private readonly ProductService productService;

        private Product? selectedProduct;

        private string productName = string.Empty;
        private string category = string.Empty;
        private string priceText = string.Empty;
        private string stockText = string.Empty;
        private string status = "Available";

        public ObservableCollection<Product> Products { get; set; }

        public Product? SelectedProduct
        {
            get { return selectedProduct; }
            set
            {
                selectedProduct = value;
                OnPropertyChanged();

                if (selectedProduct != null)
                {
                    ProductName = selectedProduct.ProductName;
                    Category = selectedProduct.Category;
                    PriceText = selectedProduct.Price.ToString();
                    StockText = selectedProduct.StockQty.ToString();
                    Status = selectedProduct.Status;
                }
            }
        }

        public string ProductName
        {
            get { return productName; }
            set
            {
                productName = value;
                OnPropertyChanged();
            }
        }

        public string Category
        {
            get { return category; }
            set
            {
                category = value;
                OnPropertyChanged();
            }
        }

        public string PriceText
        {
            get { return priceText; }
            set
            {
                priceText = value;
                OnPropertyChanged();
            }
        }

        public string StockText
        {
            get { return stockText; }
            set
            {
                stockText = value;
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

        public ICommand AddProductCommand { get; set; }
        public ICommand UpdateProductCommand { get; set; }
        public ICommand DeleteProductCommand { get; set; }
        public ICommand ClearFormCommand { get; set; }

        public AdminViewModel()
        {
            productService = new ProductService();

            Products = new ObservableCollection<Product>();

            AddProductCommand = new RelayCommand(AddProduct);
            UpdateProductCommand = new RelayCommand(UpdateProduct);
            DeleteProductCommand = new RelayCommand(DeleteProduct);
            ClearFormCommand = new RelayCommand(ClearForm);

            LoadProducts();
        }

        private void LoadProducts()
        {
            Products.Clear();

            foreach (Product product in productService.GetProducts())
            {
                Products.Add(product);
            }
        }

        private void AddProduct(object? parameter)
        {
            if (!ValidateProductInput(out decimal price, out int stock))
            {
                return;
            }

            Product product = new Product
            {
                ProductName = ProductName,
                Category = Category,
                Price = price,
                StockQty = stock,
                Status = Status
                
            };

            productService.InsertProduct(product);

            LoadProducts();
            ClearForm(null);

            MessageBox.Show("Product added successfully.");
        }

        private void UpdateProduct(object? parameter)
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }

            if (!ValidateProductInput(out decimal price, out int stock))
            {
                return;
            }

            SelectedProduct.ProductName = ProductName;
            SelectedProduct.Category = Category;
            SelectedProduct.Price = price;
            SelectedProduct.StockQty = stock;
            SelectedProduct.Status = Status;

            productService.UpdateProduct(SelectedProduct);

            LoadProducts();
            ClearForm(null);

            MessageBox.Show("Product updated successfully.");
        }

        private void DeleteProduct(object? parameter)
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            productService.DeleteProduct(SelectedProduct.ProductId);

            LoadProducts();
            ClearForm(null);

            MessageBox.Show("Product deleted successfully.");
        }

        private void ClearForm(object? parameter)
        {
            SelectedProduct = null;
            ProductName = string.Empty;
            Category = string.Empty;
            PriceText = string.Empty;
            StockText = string.Empty;
            Status = "Available";
        }

        private bool ValidateProductInput(out decimal price, out int stock)
        {
            price = 0;
            stock = 0;

            if (string.IsNullOrWhiteSpace(ProductName) ||
                string.IsNullOrWhiteSpace(Category) ||
                string.IsNullOrWhiteSpace(PriceText) ||
                string.IsNullOrWhiteSpace(StockText))
            {
                MessageBox.Show("Please fill all product fields.");
                return false;
            }

            if (!decimal.TryParse(PriceText, out price))
            {
                MessageBox.Show("Price must be a valid number.");
                return false;
            }

            if (!int.TryParse(StockText, out stock))
            {
                MessageBox.Show("Stock quantity must be a valid whole number.");
                return false;
            }

            if (price <= 0)
            {
                MessageBox.Show("Price must be greater than zero.");
                return false;
            }

            if (stock < 0)
            {
                MessageBox.Show("Stock quantity cannot be negative.");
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