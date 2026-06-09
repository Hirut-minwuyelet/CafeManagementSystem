using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CafeManagementSystem.Models;

namespace CafeManagementSystem.Interfaces
{
    public interface IProductService
    {
        List<Product> GetProducts();

        void InsertProduct(Product product);

        void UpdateProduct(Product product);

        void DeleteProduct(int productId);
    }
}
