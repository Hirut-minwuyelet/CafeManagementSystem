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
    public class CashierViewModel : INotifyPropertyChanged
    {
        private readonly OrderService orderService;
        private readonly PaymentService paymentService;

        private Order? selectedOrder;
        private string amountPaidText = string.Empty;
        private string paymentMethod = "Cash";
        private decimal changeAmount;

        public ObservableCollection<Order> Orders { get; set; }

        public Order? SelectedOrder
        {
            get { return selectedOrder; }
            set
            {
                selectedOrder = value;
                OnPropertyChanged();

                AmountPaidText = string.Empty;
                ChangeAmount = 0;
            }
        }

        public string AmountPaidText
        {
            get { return amountPaidText; }
            set
            {
                amountPaidText = value;
                OnPropertyChanged();
            }
        }

        public string PaymentMethod
        {
            get { return paymentMethod; }
            set
            {
                paymentMethod = value;
                OnPropertyChanged();
            }
        }

        public decimal ChangeAmount
        {
            get { return changeAmount; }
            set
            {
                changeAmount = value;
                OnPropertyChanged();
            }
        }

        public ICommand ProcessPaymentCommand { get; set; }
        public ICommand RefreshOrdersCommand { get; set; }

        public CashierViewModel()
        {
            orderService = new OrderService();
            paymentService = new PaymentService();

            Orders = new ObservableCollection<Order>();

            ProcessPaymentCommand = new RelayCommand(ProcessPayment);
            RefreshOrdersCommand = new RelayCommand(RefreshOrders);

            LoadOrders();
        }

        private void LoadOrders()
        {
            Orders.Clear();

            foreach (Order order in orderService.GetOrders())
            {
                if (order.Status == OrderStatus.Pending)
                {
                    Orders.Add(order);
                }
            }
        }

        private void ProcessPayment(object? parameter)
        {
            if (SelectedOrder == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            if (!decimal.TryParse(AmountPaidText, out decimal amountPaid))
            {
                MessageBox.Show("Please enter a valid amount paid.");
                return;
            }

            Payment payment = new Payment
            {
                OrderId = SelectedOrder.OrderId,
                AmountPaid = amountPaid,
                Discount = 0,
                PaymentMethod = PaymentMethod
            };

            bool paidSuccessfully = payment.ProcessPayment(SelectedOrder.TotalAmount);

            if (!paidSuccessfully)
            {
                MessageBox.Show("Amount paid is not enough.");
                return;
            }

            ChangeAmount = payment.ChangeAmount;

            paymentService.CompletePayment(payment);

            string receipt =
     "Nova's Cafe Receipt\n\n" +
     "Order ID: " + SelectedOrder.OrderId + "\n" +
     "Customer: " + SelectedOrder.CustomerName + "\n" +
     "Phone: " + SelectedOrder.CustomerPhone + "\n" +
     "Total: " + SelectedOrder.TotalAmount + " birr\n" +
     "Amount Paid: " + payment.AmountPaid + " birr\n" +
     "Change: " + ChangeAmount + " birr\n" +
     "Payment Method: " + payment.PaymentMethod + "\n" +
     "Status: Completed\n\n" +
     "Thank you for visiting Nova's Cafe!";

            MessageBox.Show(receipt, "Receipt");

            RefreshOrders(null);
        }

        private void RefreshOrders(object? parameter)
        {
            SelectedOrder = null;
            AmountPaidText = string.Empty;
            ChangeAmount = 0;

            LoadOrders();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}