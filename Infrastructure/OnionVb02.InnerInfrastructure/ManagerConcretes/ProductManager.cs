using AutoMapper;
using OnionVb02.Application.DTOClasses;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Contract.RepositoryInterfaces;
using OnionVb02.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OnionVb02.InnerInfrastructure.Delegates.ErrorHandlerDelegate;

namespace OnionVb02.InnerInfrastructure.ManagerConcretes
{
    public class ProductManager : BaseManager<ProductDto, Product>, IProductManager
    {
        private readonly IProductRepository _repository ;
        public ProductManager(IProductRepository repository, IMapper mapper, ErrorHandler errorHandler) : base(repository, mapper, errorHandler)
        {
            _repository = repository;
        }
    }
}
