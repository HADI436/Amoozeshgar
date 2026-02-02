using BlogModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TicketModule.Core.Services;
using TicketModule.Data;

namespace TicketModule
{
    public static class TicketBootstraper
    {
        public static IServiceCollection InitBlogModule(this IServiceCollection services,IConfiguration config)
        {
            services.AddDbContext<TicketContext>(option =>
            {
                option.UseSqlServer(config.GetConnectionString("Ticket_Context"));
            });
            services.AddAutoMapper(cfg => {
                cfg.AddProfile<MapperProfile>();
            }, Assembly.GetExecutingAssembly());
            services.AddScoped<ITicketService, TicketService>();
            return services;
        }
    }
}
