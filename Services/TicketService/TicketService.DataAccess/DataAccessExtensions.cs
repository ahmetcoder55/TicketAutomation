using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.DataAccess.Abstract.Repositories;
using TicketService.DataAccess.Abstract.UnitOfWorks;
using TicketService.DataAccess.Concrete.Repositories;
using TicketService.DataAccess.Context;
using TicketService.DataAccess.UnitOfWorks;

namespace TicketService.DataAccess
{
    public static class DataAccessExtensions
    {
        public static void ConfigureDatabase(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<TicketDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
        }

        public static void AddDataAccessServices(this IServiceCollection services)
        {
            services.AddScoped<IVenueRepository, VenueRepository>();
            services.AddScoped<IEventRepository, EventRepository>();
            services.AddScoped<ISeatRepository, SeatRepository>();
            services.AddScoped<ITicketRepository, TicketRepository>();
            services.AddScoped<ITicketOrderRepository, TicketOrderRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }
    }
}
