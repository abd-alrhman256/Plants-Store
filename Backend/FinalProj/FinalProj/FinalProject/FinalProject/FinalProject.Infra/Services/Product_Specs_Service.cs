using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;

namespace FinalProject.Infra.Services
{
    public class Product_Specs_Service : IProduct_Specs_Service
    {
        private readonly IProduct_Specs_Repository productSpecsRepository;

        public Product_Specs_Service(IProduct_Specs_Repository productSpecsRepository)
        {
            this.productSpecsRepository = productSpecsRepository;
        }

        public List<ProductSpec> GET_ALL_PRODUCT_SPECS()
        {
            return productSpecsRepository.GET_ALL_PRODUCT_SPECS();
        }

        public List<ProductSpec> GET_SPECS_BY_PRODUCT_ID(int productId)
        {
            return productSpecsRepository.GET_SPECS_BY_PRODUCT_ID(productId);
        }

        public ProductSpec? GET_SPEC_BY_ID(int specId)
        {
            return productSpecsRepository.GET_SPEC_BY_ID(specId);
        }

        public void CREATE_PRODUCT_SPEC(ProductSpec spec)
        {
            productSpecsRepository.CREATE_PRODUCT_SPEC(spec);
        }

        public void UPDATE_PRODUCT_SPEC(ProductSpec spec)
        {
            productSpecsRepository.UPDATE_PRODUCT_SPEC(spec);
        }

        public void DELETE_PRODUCT_SPEC(int specId)
        {
            productSpecsRepository.DELETE_PRODUCT_SPEC(specId);
        }
    }
}
