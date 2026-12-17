using FinalProject.Core.Common;
using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Repository
{
    public class Product_Repository : IProduct_Repository
    {
        private readonly IDbContext dbContext;

        public Product_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<ProductListItem> GET_ALL_PRODUCTS()
        {
            return SEARCH_PRODUCTS(null, null, null, null, null, null, "name", "asc", 1, 100);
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
            return OracleParameters.Query<ProductListItem>(
                dbContext.Connection,
                "PRODUCT_PACKAGE.SEARCH_PRODUCTS",
                parameters =>
                {
                    parameters.Add("P_SEARCH", search, OracleDbType.Varchar2);
                    parameters.Add("P_CATEGORY_ID", categoryId, OracleDbType.Decimal);
                    parameters.Add("P_PLANT_TYPE_ID", plantTypeId, OracleDbType.Decimal);
                    parameters.Add("P_LIGHT_ID", lightId, OracleDbType.Decimal);
                    parameters.Add("P_MIN_PRICE", minPrice, OracleDbType.Decimal);
                    parameters.Add("P_MAX_PRICE", maxPrice, OracleDbType.Decimal);
                    parameters.Add("P_SORT_BY", sortBy, OracleDbType.Varchar2);
                    parameters.Add("P_SORT_DIR", sortDir, OracleDbType.Varchar2);
                    parameters.Add("P_PAGE", page, OracleDbType.Decimal);
                    parameters.Add("P_PAGE_SIZE", pageSize, OracleDbType.Decimal);
                });
        }

        public List<ProductListItem> GET_FEATURED_PRODUCTS()
        {
            return OracleParameters.Query<ProductListItem>(
                dbContext.Connection,
                "PRODUCT_PACKAGE.GET_FEATURED_PRODUCTS");
        }

        public List<ProductListItem> GET_BEST_SELLERS()
        {
            return OracleParameters.Query<ProductListItem>(
                dbContext.Connection,
                "PRODUCT_PACKAGE.GET_BEST_SELLERS");
        }

        public ProductListItem? GET_PRODUCT_BY_ID(int productId)
        {
            return OracleParameters.Query<ProductListItem>(
                dbContext.Connection,
                "PRODUCT_PACKAGE.GET_PRODUCT_BY_ID",
                parameters => parameters.Add("P_PRODUCT_ID", productId, OracleDbType.Decimal))
                .FirstOrDefault();
        }

        public void CREATE_PRODUCT(Product product)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "PRODUCT_PACKAGE.CREATE_PRODUCT",
                parameters =>
                {
                    // Product information
                    parameters.Add("P_CATEGORY_ID",
                        product.CategoryId, OracleDbType.Decimal);

                    parameters.Add("P_NAME",
                        product.Name, OracleDbType.Varchar2);

                    parameters.Add("P_DESCRIPTION",
                        product.Description, OracleDbType.Varchar2);

                    parameters.Add("P_PRICE",
                        product.Price, OracleDbType.Decimal);

                    parameters.Add("P_IMAGE_URL",
                        product.ImageUrl, OracleDbType.Varchar2);

                    parameters.Add("P_IS_PLANT",
                        product.IsPlant == true ? 1 : 0, OracleDbType.Int32);

                    parameters.Add("P_IS_FEATURED",
                        product.IsFeatured == true ? 1 : 0, OracleDbType.Int32);

                    parameters.Add("P_IS_ACTIVE",
                        product.IsActive == false ? 0 : 1, OracleDbType.Int32);

                    // Plant information
                    parameters.Add("P_PLANT_TYPE_ID",
                        product.PlantDetail?.PlantTypeId, OracleDbType.Decimal);

                    parameters.Add("P_LIGHT_ID",
                        product.PlantDetail?.LightId, OracleDbType.Decimal);

                    parameters.Add("P_WATERING_ID",
                        product.PlantDetail?.WateringId, OracleDbType.Decimal);

                    parameters.Add("P_CARE_INSTRUCTIONS",
                        product.PlantDetail?.CareInstructions, OracleDbType.Varchar2);

                    parameters.Add("P_MATURE_HEIGHT_CM",
                        product.PlantDetail?.MatureHeightCm, OracleDbType.Decimal);

                    parameters.Add("P_PET_SAFE",
                        product.PlantDetail?.PetSafe == true ? 1 :
                        product.PlantDetail?.PetSafe == false ? 0 : (int?)null,
                        OracleDbType.Int32);
                });
        }

        public void UPDATE_PRODUCT(Product product)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "PRODUCT_PACKAGE.UPDATE_PRODUCT",
                parameters =>
                {
                    parameters.Add("P_PRODUCT_ID", product.ProductId, OracleDbType.Decimal);
                    parameters.Add("P_CATEGORY_ID", product.CategoryId, OracleDbType.Decimal);
                    parameters.Add("P_NAME", product.Name, OracleDbType.Varchar2);
                    parameters.Add("P_DESCRIPTION", product.Description, OracleDbType.Varchar2);
                    parameters.Add("P_PRICE", product.Price, OracleDbType.Decimal);
                    parameters.Add("P_IMAGE_URL", product.ImageUrl, OracleDbType.Varchar2);
                    parameters.Add("P_IS_PLANT", product.IsPlant == true ? 1 : 0, OracleDbType.Int32);
                    parameters.Add("P_IS_FEATURED", product.IsFeatured == true ? 1 : 0, OracleDbType.Int32);
                    parameters.Add("P_IS_ACTIVE", product.IsActive == false ? 0 : 1, OracleDbType.Int32);
                });
        }

        public void DELETE_PRODUCT(int productId)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "PRODUCT_PACKAGE.DELETE_PRODUCT",
                parameters => parameters.Add("P_PRODUCT_ID", productId, OracleDbType.Decimal));
        }
    }
}
