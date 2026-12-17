using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;

namespace FinalProject.Infra.Services
{
    public class Product_Service : IProduct_Service
    {
        private readonly IProduct_Repository productRepository;

        public Product_Service(IProduct_Repository productRepository)
        {
            this.productRepository = productRepository;
        }

        public List<ProductListItem> GET_ALL_PRODUCTS()
        {
            return productRepository.GET_ALL_PRODUCTS();
        }

        public List<ProductListItem> SEARCH_PRODUCTS(
            string? search,
            int? categoryId,
            int? plantTypeId,
            int? lightId,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortBy,
            string? sortDir,
            int page,
            int pageSize)
        {
            return productRepository.SEARCH_PRODUCTS(
                search,
                categoryId,
                plantTypeId,
                lightId,
                minPrice,
                maxPrice,
                sortBy,
                sortDir,
                page,
                pageSize);
        }

        public List<ProductListItem> GET_FEATURED_PRODUCTS()
        {
            return productRepository.GET_FEATURED_PRODUCTS();
        }

        public List<ProductListItem> GET_BEST_SELLERS()
        {
            return productRepository.GET_BEST_SELLERS();
        }

        public ProductListItem? GET_PRODUCT_BY_ID(int productId)
        {
            return productRepository.GET_PRODUCT_BY_ID(productId);
        }

        public void CREATE_PRODUCT(Product product)
        {
            productRepository.CREATE_PRODUCT(product);
        }

        public void UPDATE_PRODUCT(Product product)
        {
            productRepository.UPDATE_PRODUCT(product);
        }

        public void DELETE_PRODUCT(int productId)
        {
            productRepository.DELETE_PRODUCT(productId);
        }
    }
}
