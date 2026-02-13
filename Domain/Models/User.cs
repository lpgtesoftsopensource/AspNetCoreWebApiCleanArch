using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchApi.Domain.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanArchApi.Domain.Models
{
    [Table("User")]
    public class User:BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
    }
}