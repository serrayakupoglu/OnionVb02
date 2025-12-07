using OnionVb02.Application.CqrsAndMediatr.CQRS.Results.OrderDetailResults;
using OnionVb02.Contract.RepositoryInterfaces;
using OnionVb02.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.OrderDetails
{
    public class GetOrderDetailsQueryHandler
    {
        private readonly IOrderDetailRepository _repository;

        public GetOrderDetailsQueryHandler(IOrderDetailRepository repository)
        {
            _repository = repository;
        }


        public async Task<List<GetOrderDetailQueryResult>> Handle()
        {
            List<OrderDetail> values = await _repository.GetAllAsync();

            return values.Select(x => new GetOrderDetailQueryResult
            {
                ProductId = x.ProductId,
                OrderId = x.OrderId,

            }).ToList();
        }
    }
}
