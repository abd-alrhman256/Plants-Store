
using Dapper;
using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Linq;

namespace FinalProject.Infra.Repository
{
    public class Plant_Details_Repository : IPlant_Details_Repository
    {
        private readonly IDbContext dbContext;

        public Plant_Details_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<PlantDetail> GET_PLANT_DETAILS()
        {
            return OracleParameters.Query<PlantDetail>(
                dbContext.Connection,
                "PLANT_DETAILS_PACKAGE.GET_PLANT_DETAILS");
        }

        public List<PlantDetail> GET_PLANT_DETAILS_BY_PRODUCT_ID(int productId)
        {
            return OracleParameters.Query<PlantDetail>(
                dbContext.Connection,
                "PLANT_DETAILS_PACKAGE.GET_PLANT_DETAILS_BY_PRODUCT_ID",
                parameters => parameters.Add("P_PRODUCT_ID", productId, OracleDbType.Decimal));
        }

        public void ADD_PLANT_DETAILS(int productId, int plantTypeId)
        {
            var parameters = new DynamicParameters();

            parameters.Add("P_PRODUCT_ID", productId);
            parameters.Add("P_PLANT_TYPE_ID", plantTypeId);

            dbContext.Connection.Execute(
                "PLANT_DETAILS_PACKAGE.ADD_PLANT_DETAILS",
                param: parameters,
                commandType: System.Data.CommandType.StoredProcedure
            );
        }

        public void UPDATE_PLANT_DETAILS(int productId, int plantTypeId)
        {
            var parameters = new DynamicParameters();

            parameters.Add("P_PRODUCT_ID", productId);
            parameters.Add("P_PLANT_TYPE_ID", plantTypeId);

            dbContext.Connection.Execute(
                "PLANT_DETAILS_PACKAGE.UPDATE_PLANT_DETAILS",
                param: parameters,
                commandType: System.Data.CommandType.StoredProcedure
            );
        }

        public void DELETE_PLANT_DETAILS(int productId)
        {
            var parameters = new DynamicParameters();

            parameters.Add("P_PRODUCT_ID", productId);

            dbContext.Connection.Execute(
                "PLANT_DETAILS_PACKAGE.DELETE_PLANT_DETAILS",
                param: parameters,
                commandType: System.Data.CommandType.StoredProcedure
            );
        }
    }
}
