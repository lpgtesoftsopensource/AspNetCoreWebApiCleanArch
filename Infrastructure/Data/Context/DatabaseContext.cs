using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchApi.Domain.Models;
using CleanArchApi.Domain.Models.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CleanArchApi.Infrastructure.Data.Context
{
    public class DatabaseContext:DbContext
    {
        public DatabaseContext()
        {

        }

        public DatabaseContext(DbContextOptions<DatabaseContext> options): base(options)
        {
            
        }

        public DbSet<User> Users {get;set;}
        public override int SaveChanges()
        {
            var entries= ChangeTracker
            .Entries()
            .Where(e=>e.Entity is BaseEntity && (
                   e.State==EntityState.Added
                   || e.State==EntityState.Modified));

            return base.SaveChanges();
        }

    }
}