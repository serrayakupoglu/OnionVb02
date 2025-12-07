using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.AppUserProfiles;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Categories;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.OrderDetails;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Orders;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Products;
using OnionVb02.Application.CqrsAndMediatr.Mediator.Handlers.Modify;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionVb02.Application.MappingProfiles
{
    public  class HandlerMappingProfile:Profile
    {
        public HandlerMappingProfile()
        {
            CreateMap<CreateAppUserCommandHandler, AppUser>();
            CreateMap<UpdateAppUserCommandHandler, AppUser>();
            CreateMap<RemoveAppUserCommandHandler, AppUser>();

            CreateMap<CreateAppUserProfileCommandHandler, AppUserProfile>();
            CreateMap<UpdateAppUserProfileCommandHandler, AppUserProfile>();
            CreateMap<RemoveAppUserProfileCommandHandler, AppUserProfile>();

            CreateMap<CreateCategoryCommandHandler, Category>();
            CreateMap<UpdateCategoryCommandHandler, Category>();
            CreateMap<RemoveCategoryCommandHandler, Category>();

            CreateMap<CreateProductCommandHandler, Product>();
            CreateMap<UpdateProductCommandHandler, Product>();
            CreateMap<RemoveProductCommandHandler, Product>();

            CreateMap<CreateOrderCommandHandler, Order>();
            CreateMap<UpdateOrderCommandHandler, Order>();
            CreateMap<RemoveOrderCommandHandler, Order>();         
            
            CreateMap<CreateOrderDetailCommandHandler, OrderDetail>();
            CreateMap<UpdateOrderDetailCommandHandler, OrderDetail>();
            CreateMap<RemoveOrderDetailCommandHandler, OrderDetail>();
        }
    }
}

