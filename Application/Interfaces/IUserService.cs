using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchApi.Application.ViewModels.User;

namespace CleanArchApi.Application.Interfaces
{
    public interface IUserService
    {
        UserListViewModel GetUsers();
        UserViewModel GetUserByID(int id);
        UserViewModel AddUser(UserViewModel userRequest);
        void EditUser (UserViewModel userRequest);
        bool DeleteUser(int id);
         
    }
}