using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchApi.Domain.Interfaces;
using CleanArchApi.Domain.Models;
using CleanArchApi.Infrastructure.Data.Context;
using CleanArchApi.Infrastructure.Data.Repositories.Base;

namespace CleanArchApi.Infrastructure.Data.Repositories
{
    public class UserRepository: BaseRepository<User>, IUserRepository
    {
        public UserRepository (DatabaseContext dbContext): base(dbContext)
        {

        }
    }
}