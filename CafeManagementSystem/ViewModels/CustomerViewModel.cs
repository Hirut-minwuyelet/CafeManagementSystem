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
    public class CustomerViewModel : INotifyPropertyChanged
    {
        private readonly ProductService productService;
        private readonly OrderService orderService;

        private Product? selectedProduct;
        private OrderItem? selectedCartItem;

        private int selectedQuantity = 1;
        private decimal totalAmount;

        private string customerName = "";
        private string customerPhone = string.Empty;

        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<OrderItem> CartItems { get; set; }

        public Product? SelectedProduct
        {
            get { return selectedProduct; }
            set
            {
                selectedProduct = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedProductName));
                OnPropertyChanged(nameof(SelectedProductCategory));
                OnPropertyChanged(nameof(SelectedProductPrice));
                OnPropertyChanged(nameof(HasSelectedProduct));
            }
        }

        public OrderItem? SelectedCartItem
        {
            get { return selectedCartItem; }
            set
            {
                selectedCartItem = value;
                OnPropertyChanged();
            }
        }

        public int SelectedQuantity
        {
            get { return selectedQuantity; }
            set
            {
                selectedQuantity = value;
                OnPropertyChanged();
            }
        }

        public decimal TotalAmount
        {
            get { return totalAmount; }
            set
            {
                totalAmount = value;
                OnPropertyChanged();
            }
        }

        public string CustomerName
        {
            get { return customerName; }
            set
            {
                customerName = value;
                OnPropertyChanged();
            }
        }

        public string CustomerPhone
        {
            get { return customerPhone; }
            set
            {
                customerPhone = value;
                OnPropertyChanged();
            }
        }

        public string SelectedProductName
        {
            get
            {
                return SelectedProduct == null ? "Select a Product" : SelectedProduct.ProductName;
            }
        }

        public string SelectedProductCategory
        {
            get
            {
                return SelectedProduct == null
                    ? "Product details will appear here after you choose an item from the menu."
                    : SelectedProduct.Category;
            }
        }

        public string SelectedProductPrice
        {
            get
            {
                return SelectedProduct == null ? string.Empty : $"{SelectedProduct.Price} birr";
            }
        }

        public bool HasSelectedProduct
        {
            get { return SelectedProduct != null; }
        }

        public ICommand AddToCartCommand { get; set; }
        public ICommand DeleteCartItemCommand { get; set; }
        public ICommand ResetCartCommand { get; set; }
        public ICommand PlaceOrderCommand { get; set; }

        public CustomerViewModel()
        {
            productService = new ProductService();
            orderService = new OrderService();

            Products = new ObservableCollection<Product>();
            CartItems = new ObservableCollection<OrderItem>();

            AddToCartCommand = new RelayCommand(AddToCart);
            DeleteCartItemCommand = new RelayCommand(DeleteCartItem);
            ResetCartCommand = new RelayCommand(ResetCart);
            PlaceOrderCommand = new RelayCommand(PlaceOrder);

            LoadProducts();
        }

        private void LoadProducts()
        {
            Products.Clear();

            foreach (Product product in productService.GetProducts())
            {
                if (product.Status == "Available" && product.StockQty > 0)
                {
                    Products.Add(product);
                }
            }
        }

        private void AddToCart(object? parameter)
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            if (SelectedQuantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return;
            }

            if (SelectedQuantity > SelectedProduct.StockQty)
            {
                MessageBox.Show("Not enough stock available.");
                return;
            }

            OrderItem item = new OrderItem
            {
                ProductId = SelectedProduct.ProductId,
                ProductName = SelectedProduct.ProductName,
                Quantity = SelectedQuantity,
                UnitPrice = SelectedProduct.Price
            };

            item.CalculateSubTotal();

            CartItems.Add(item);

            CalculateCartTotal();
        }

        private void DeleteCartItem(object? parameter)
        {
            if (SelectedCartItem == null)
            {
                MessageBox.Show("Please select an item to delete.");
                return;
            }

            CartItems.Remove(SelectedCartItem);
            SelectedCartItem = null;

            CalculateCartTotal();
        }

        private void ResetCart(object? parameter)
        {
            CartItems.Clear();
            TotalAmount = 0;
            SelectedProduct = null;
            SelectedCartItem = null;
            SelectedQuantity = 1;
        }

        private void PlaceOrder(object? parameter)
        {
            if (CartItems.Count == 0)
            {
                MessageBox.Show("Please add at least one item to the cart.");
                return;
            }

            if (string.IsNullOrWhiteSpace(CustomerName))
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            Order order = new Order
            {
                CustomerName = CustomerName,
                CustomerPhone = CustomerPhone,
                CashierId = 0,
                TotalAmount = TotalAmount,
                Status = OrderStatus.Pending
            };

            foreach (OrderItem item in CartItems)
            {
                order.Items.Add(item);
            }

            orderService.CreateOrder(order);

            MessageBox.Show("Order placed successfully.");

            ResetCart(null);
            CustomerName = string.Empty;
            CustomerPhone = string.Empty;
            LoadProducts();
        }

        private void CalculateCartTotal()
        {
            TotalAmount = 0;

            foreach (OrderItem item in CartItems)
            {
                TotalAmount += item.SubTotal;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}