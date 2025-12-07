using Microsoft.Extensions.DependencyInjection;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnionVb02.ValidatorStructor.Validators;

namespace OnionVb02.ValidatorStructor.DependencyResolvers
{
    public static class ValidationResolver
    {
        public static void AddValidationService(this IServiceCollection services)
        {

            services.AddScoped<AppUserProfileValidator>();
            services.AddScoped<AppUserValidator>();
            services.AddScoped<CategoryValidator>();
            services.AddScoped<ProductValidator>();
            services.AddScoped<OrderDetailValidator>();
            services.AddScoped<OrderValidator>();

        }
    }
}


