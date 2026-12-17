using FinalProject.Core.Models;

namespace FinalProject.Core.Repository
{
    public interface IProduct_Specs_Repository
    {
        List<ProductSpec> GET_ALL_PRODUCT_SPECS();

        List<ProductSpec> GET_SPECS_BY_PRODUCT_ID(int productId);

        ProductSpec? GET_SPEC_BY_ID(int specId);

        void CREATE_PRODUCT_SPEC(ProductSpec spec);

        void UPDATE_PRODUCT_SPEC(ProductSpec spec);

        void DELETE_PRODUCT_SPEC(int specId);
    }
}
