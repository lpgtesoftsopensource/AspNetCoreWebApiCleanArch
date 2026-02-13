using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
//using System.Data.Entity.Core;
using System.Text;

namespace CleanArchApi.Domain.Models.Base
{   
    public abstract class BaseEntity
    {       
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]           
        [System.ComponentModel.DataAnnotations.Key]
        public int Id { get; set; }
    }
}