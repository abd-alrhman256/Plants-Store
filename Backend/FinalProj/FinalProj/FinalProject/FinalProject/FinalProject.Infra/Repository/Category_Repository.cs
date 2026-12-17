using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Repository
{
    public class Category_Repository : ICategory_Repository
    {
        private readonly IDbContext dbContext;

        public Category_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Category> GET_ALL_CATEGORIES()
        {
            return OracleParameters.Query<Category>(
                dbContext.Connection,
                "CATEGORY_PACKAGE.GET_ALL_CATEGORIES");
        }

        public Category? GET_CATEGORY_BY_ID(int categoryId)
        {
            return OracleParameters.Query<Category>(
                dbContext.Connection,
                "CATEGORY_PACKAGE.GET_CATEGORY_BY_ID",
                parameters => parameters.Add("P_CATEGORY_ID", categoryId, OracleDbType.Decimal))
                .FirstOrDefault();
        }

        public void CREATE_CATEGORY(Category category)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "CATEGORY_PACKAGE.CREATE_CATEGORY",
                parameters =>
                {
                    parameters.Add("P_NAME", category.Name, OracleDbType.Varchar2);
                    parameters.Add("P_DESCRIPTION", category.Description, OracleDbType.Varchar2);
                    parameters.Add("P_IMAGE_URL", category.ImageUrl, OracleDbType.Varchar2);
                    parameters.Add("P_IS_ACTIVE", category.IsActive == false ? 0 : 1, OracleDbType.Int32);
                });
        }

        public void UPDATE_CATEGORY(Category category)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "CATEGORY_PACKAGE.UPDATE_CATEGORY",
                parameters =>
                {
                    parameters.Add("P_CATEGORY_ID", category.CategoryId, OracleDbType.Decimal);
                    parameters.Add("P_NAME", category.Name, OracleDbType.Varchar2);
                    parameters.Add("P_DESCRIPTION", category.Description, OracleDbType.Varchar2);
                    parameters.Add("P_IMAGE_URL", category.ImageUrl, OracleDbType.Varchar2);
                    parameters.Add("P_IS_ACTIVE", category.IsActive == false ? 0 : 1, OracleDbType.Int32);
                });
        }

        public void DELETE_CATEGORY(int categoryId)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "CATEGORY_PACKAGE.DELETE_CATEGORY",
                parameters => parameters.Add("P_CATEGORY_ID", categoryId, OracleDbType.Decimal));
        }
    }
}
