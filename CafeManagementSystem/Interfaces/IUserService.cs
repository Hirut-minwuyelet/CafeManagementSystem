using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CafeManagementSystem.Models;

namespace CafeManagementSystem.Interfaces
{
    public interface IUserService
    {
        List<User> GetUsers();

        void InsertUser(User user);

        void UpdateUser(User user);

        void DeleteUser(int userId);
    }
}