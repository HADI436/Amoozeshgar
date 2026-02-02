using FluentValidation;

using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using UserModule.Core.Commands.Users.Register;
using UserModule.Core.Services;
using UserModule.Data;
using BlogModule;
using AutoMapper;
using BlogModule.Services;

namespace UserModule.Core;

public static class UserModuleBootstrapper
{
    
    public static IServiceCollection InitUserModule(this IServiceCollection services, IConfiguration config)
    {
         services.AddDbContext<UserContext>(option =>
        {
            option.UseSqlServer(config.GetConnectionString("User_Context"));
        });

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(UserModuleBootstrapper).Assembly));



        services.AddScoped<IRoleFacade, RoleFacade>();
        services.AddScoped<IUserFacade, UserFacade>();

        services.AddAutoMapper(cfg => { }, typeof(UserModuleBootstrapper).Assembly);
        services.AddMediatR(typeof(UserModuleBootstrapper).Assembly);

        return services;
    }
}