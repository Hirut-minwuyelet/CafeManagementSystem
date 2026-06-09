using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeManagementSystem.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal SubTotal { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal CalculateSubTotal()
        {
            SubTotal = Quantity * UnitPrice;
            return SubTotal;
        }
    }
}
