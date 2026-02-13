using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using CleanArchApi.Application.ViewModels.Base;

namespace CleanArchApi.Application.ViewModels.User
{
    public class UserViewModel: BaseViewModel
    {
        [Required]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
    }
}


