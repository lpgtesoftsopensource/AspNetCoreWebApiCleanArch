using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanArchApi.Application.ViewModels.User
{
    public class UserListViewModel
    {
        public IEnumerable<UserViewModel> users {get;set;}
    }
}