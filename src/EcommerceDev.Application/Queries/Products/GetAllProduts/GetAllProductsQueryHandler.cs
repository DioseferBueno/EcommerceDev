using EcommerceDev.Application.Common;

namespace EcommerceDev.Application.Queries.Products.GetAllProduts
{
    public class GetAllProductsQueryHandler
        : IHandler<GetAllProductsQuery,ResultViewModel<List<GetAllProductsItemViewModel>>>
    {
        public Task<ResultViewModel<List<GetAllProductsItemViewModel>>> HandleAsync(GetAllProductsQuery request)
        {
            throw new NotImplementedException();
        }
    }
}
