using FinalProject.Core.DTO;
using FinalProject.Core.Models;

namespace FinalProject.Core.Repository
{
    public interface IProduct_Repository
    {
        List<ProductListItem> GET_ALL_PRODUCTS();

        List<ProductListItem> SEARCH_PRODUCTS(
            string? search,
            int? categoryId,
            int? plantTypeId,
            int? lightId,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortBy,
            string? sortDir,
            int page,
            int pageSize);

        List<ProductListItem> GET_FEATURED_PRODUCTS();

        List<ProductListItem> GET_BEST_SELLERS();

        ProductListItem? GET_PRODUCT_BY_ID(int productId);

        void CREATE_PRODUCT(Product product);

        void UPDATE_PRODUCT(Product product);

        void DELETE_PRODUCT(int productId);
    }
}
