using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchApi.Domain.Models;
using CleanArchApi.Domain.Interfaces.Base;

namespace CleanArchApi.Domain.Interfaces
{
    public interface IUserRepository: IBaseRepository<User>
    {
        
    }
}