using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace CafeManagementSystem.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int OrderId { get; set; }

        public decimal AmountPaid { get; set; }

        public decimal Discount { get; set; }

        public decimal ChangeAmount { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public DateTime PaymentDate { get; set; }

        public bool ProcessPayment(decimal totalAmount)
        {
            decimal finalAmount = totalAmount - Discount;

            if (AmountPaid >= finalAmount)
            {
                ChangeAmount = AmountPaid - finalAmount;
                return true;
            }

            return false;
        }
    }
}
