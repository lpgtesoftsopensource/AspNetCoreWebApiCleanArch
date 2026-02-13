using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using CleanArchApi.Domain.Models;
using CleanArchApi.Domain.Models.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace CleanArchApi.Infrastructure.Data.Context
{
    public class DatabaseContextSeed
    
    {
        public static async Task SeedAsync(DatabaseContext libraryDbContext,ILoggerFactory loggerFactory, int? retry =0)
        {
            int retryForAvailability=retry.Value;
            try
            {
                libraryDbContext.Database.Migrate();
                libraryDbContext.Database.EnsureCreated();
                await SeedUsersAsync(libraryDbContext);
            }
            catch (System.Exception exception)
            {
                if (retryForAvailability<10)
                {
                    retryForAvailability++;
                    var log=loggerFactory.CreateLogger<DatabaseContext>();
                    log.LogError(exception.Message);
                    await SeedAsync(libraryDbContext,loggerFactory,retryForAvailability);
                }
            }
        }

        public static async Task SeedUsersAsync(DatabaseContext libraryDbContext)
        {
            if(libraryDbContext.Users.Any())
            return;

            var users= new List<User>()
            {
                new User(){
                    FirstName="User 1",
                    LastName="Description User 1",
                    Phone="111111"
                },
                 new User(){
                    FirstName="User 2",
                    LastName="Description User 2",
                    Phone="2222222"
                },
                  new User(){
                    FirstName="User 3",
                    LastName="Description User 3",
                    Phone="33333333"
                }              
            };

            libraryDbContext.Users.AddRange(users);
            await libraryDbContext.SaveChangesAsync();

        }
    }
}