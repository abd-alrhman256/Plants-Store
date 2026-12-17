using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Repository
{
    public class Product_Specs_Repository : IProduct_Specs_Repository
    {
        private readonly IDbContext dbContext;

        public Product_Specs_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<ProductSpec> GET_ALL_PRODUCT_SPECS()
        {
            return OracleParameters.Query<ProductSpec>(
                dbContext.Connection,
                "PRODUCT_SPECS_PACKAGE.GET_ALL_PRODUCT_SPECS");
        }

        public List<ProductSpec> GET_SPECS_BY_PRODUCT_ID(int productId)
        {
            return OracleParameters.Query<ProductSpec>(
                dbContext.Connection,
                "PRODUCT_SPECS_PACKAGE.GET_SPECS_BY_PRODUCT_ID",
                parameters => parameters.Add("P_PRODUCT_ID", productId, OracleDbType.Decimal));
        }

        public ProductSpec? GET_SPEC_BY_ID(int specId)
        {
            return OracleParameters.Query<ProductSpec>(
                dbContext.Connection,
                "PRODUCT_SPECS_PACKAGE.GET_SPEC_BY_ID",
                parameters => parameters.Add("P_SPEC_ID", specId, OracleDbType.Decimal))
                .FirstOrDefault();
        }

        public void CREATE_PRODUCT_SPEC(ProductSpec spec)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "PRODUCT_SPECS_PACKAGE.CREATE_PRODUCT_SPEC",
                parameters =>
                {
                    parameters.Add("P_PRODUCT_ID", spec.ProductId, OracleDbType.Decimal);
                    parameters.Add("P_SPEC_NAME", spec.SpecName, OracleDbType.Varchar2);
                    parameters.Add("P_SPEC_VALUE", spec.SpecValue, OracleDbType.Varchar2);
                });
        }

        public void UPDATE_PRODUCT_SPEC(ProductSpec spec)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "PRODUCT_SPECS_PACKAGE.UPDATE_PRODUCT_SPEC",
                parameters =>
                {
                    parameters.Add("P_SPEC_ID", spec.SpecId, OracleDbType.Decimal);
                    parameters.Add("P_PRODUCT_ID", spec.ProductId, OracleDbType.Decimal);
                    parameters.Add("P_SPEC_NAME", spec.SpecName, OracleDbType.Varchar2);
                    parameters.Add("P_SPEC_VALUE", spec.SpecValue, OracleDbType.Varchar2);
                });
        }

        public void DELETE_PRODUCT_SPEC(int specId)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "PRODUCT_SPECS_PACKAGE.DELETE_PRODUCT_SPEC",
                parameters => parameters.Add("P_SPEC_ID", specId, OracleDbType.Decimal));
        }
    }
}
