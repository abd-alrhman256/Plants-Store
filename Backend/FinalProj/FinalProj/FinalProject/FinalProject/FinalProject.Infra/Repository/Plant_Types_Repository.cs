
using Dapper;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Common;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace FinalProject.Infra.Repository
{
    public class Plant_Types_Repository : IPlant_Types_Repository
    {
        private readonly IDbContext dbContext;

        public Plant_Types_Repository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        // GET ALL PLANT TYPES
        public List<PlantType> GET_ALL_PLANT_TYPES()
        {
            return OracleParameters.Query<PlantType>(
                dbContext.Connection,
                "PLANT_TYPES_PACKAGE.GET_ALL_PLANT_TYPES"
            );
        }

        // GET PLANT TYPE BY ID
        public PlantType GET_PLANT_TYPE_BY_ID(int plantTypeId)
        {
            return OracleParameters.Query<PlantType>(
                dbContext.Connection,
                "PLANT_TYPES_PACKAGE.GET_PLANT_TYPE_BY_ID",
                parameters => parameters.Add(
                    "P_ID",
                    plantTypeId,
                    OracleDbType.Decimal
                )
            ).FirstOrDefault()!;
        }

        // CREATE PLANT TYPE
        public void CREATE_PLANT_TYPE(PlantType plantType)
        {
            var parameters = new DynamicParameters();

            parameters.Add("P_NAME", plantType.Name);
            parameters.Add("P_DESCRIPTION", plantType.Description);

            dbContext.Connection.Execute(
                "PLANT_TYPES_PACKAGE.CREATE_PLANT_TYPE",
                param: parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        // UPDATE PLANT TYPE
        public void UPDATE_PLANT_TYPE(PlantType plantType)
        {
            var parameters = new DynamicParameters();

            parameters.Add("P_ID", plantType.PlantTypeId);
            parameters.Add("P_NAME", plantType.Name);
            parameters.Add("P_DESCRIPTION", plantType.Description);

            dbContext.Connection.Execute(
                "PLANT_TYPES_PACKAGE.UPDATE_PLANT_TYPE",
                param: parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        // DELETE PLANT TYPE
        public void DELETE_PLANT_TYPE(int plantTypeId)
        {
            var parameters = new DynamicParameters();

            parameters.Add("P_ID", plantTypeId);

            dbContext.Connection.Execute(
                "PLANT_TYPES_PACKAGE.DELETE_PLANT_TYPE",
                param: parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
