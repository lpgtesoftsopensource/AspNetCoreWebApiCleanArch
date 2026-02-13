using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchApi.Application.Interfaces;
using CleanArchApi.Application.Services;
using CleanArchApi.Domain.Interfaces;
using CleanArchApi.Infrastructure.Data.Context;
using CleanArchApi.Infrastructure.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchApi.Infrastructure.IoC
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddIoCService(this IServiceCollection services)
        {
            services.AddScoped<IUserService,UserService>();
            services.AddScoped<IUserRepository,UserRepository>();
            return services;
        }
    }
}