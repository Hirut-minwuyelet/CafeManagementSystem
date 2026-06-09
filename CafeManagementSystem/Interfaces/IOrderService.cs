using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CafeManagementSystem.Models;

namespace CafeManagementSystem.Interfaces
{
    public interface IOrderService
    {
        List<Order> GetOrders();

        void CreateOrder(Order order);

        void UpdateOrderStatus(int orderId);

        void DeleteOrder(int orderId);
    }
}

