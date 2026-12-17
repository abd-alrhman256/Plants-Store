
using Dapper;
using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace FinalProject.Infra.Repository
{
    public class Plant_Care_Repository : IPlant_Care_Repository
    {
        private readonly IDbContext dbContext;

        public Plant_Care_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // Shared method for GET procedures
        private List<PlantCareInfo> GetCareGuides(
            string procedureName,
            Action<OracleParameters>? bind = null)
        {
            var parameters = new OracleParameters();
            bind?.Invoke(parameters);
            parameters.AddCursor();

            var result = dbContext.Connection.Query<
                PlantCareInfo,
                PlantType,
                LightRequirement,
                WateringFrequency,
                PlantCareInfo>(
                procedureName,
                (care, plantType, light, watering) =>
                {
                    care.PlantType = plantType;
                    care.Light = light;
                    care.Watering = watering;

                    return care;
                },
                param: parameters,
                splitOn: "PlantTypeStart,LightStart,WateringStart",
                commandType: CommandType.StoredProcedure
            );

            return result.ToList();
        }

        // GET ALL
        public List<PlantCareInfo> GET_ALL_CARE_GUIDES()
        {
            return GetCareGuides(
                "Plant_Care_Package.GET_ALL_CARE_GUIDES");
        }

        // GET BY PLANT TYPE
        public List<PlantCareInfo> GET_CARE_GUIDE_BY_TYPE(int plantTypeId)
        {
            return GetCareGuides(
                "Plant_Care_Package.GET_CARE_GUIDE_BY_TYPE",
                parameters => parameters.Add("P_PLANT_TYPE_ID", plantTypeId, OracleDbType.Decimal));
        }

        // GET BY LIGHT
        public List<PlantCareInfo> GET_CARE_GUIDES_BY_LIGHT(int lightId)
        {
            return GetCareGuides(
                "Plant_Care_Package.GET_CARE_GUIDES_BY_LIGHT",
                parameters => parameters.Add("P_LIGHT_ID", lightId, OracleDbType.Decimal));
        }

        // GET BY WATERING
        public List<PlantCareInfo> GET_CARE_GUIDES_BY_WATERING(int wateringId)
        {
            return GetCareGuides(
                "Plant_Care_Package.GET_CARE_GUIDES_BY_WATERING",
                parameters => parameters.Add("P_WATERING_ID", wateringId, OracleDbType.Decimal));
        }

        // CREATE
        public void CREATE_CARE_GUIDE(PlantCareInfo plantCareInfo)
        {
            var parameters = new DynamicParameters();

            parameters.Add("P_PLANT_TYPE_ID", plantCareInfo.PlantTypeId);
            parameters.Add("P_TITLE", plantCareInfo.Title);
            parameters.Add("P_INSTRUCTIONS", plantCareInfo.Instructions);
            parameters.Add("P_LIGHT_ID", plantCareInfo.LightId);
            parameters.Add("P_WATERING_ID", plantCareInfo.WateringId);

            dbContext.Connection.Execute(
                "Plant_Care_Package.CREATE_CARE_GUIDE",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // UPDATE
        public void UPDATE_CARE_GUIDE(PlantCareInfo plantCareInfo)
        {
            var parameters = new DynamicParameters();

            parameters.Add("P_CARE_ID", plantCareInfo.CareId);
            parameters.Add("P_PLANT_TYPE_ID", plantCareInfo.PlantTypeId);
            parameters.Add("P_TITLE", plantCareInfo.Title);
            parameters.Add("P_INSTRUCTIONS", plantCareInfo.Instructions);
            parameters.Add("P_LIGHT_ID", plantCareInfo.LightId);
            parameters.Add("P_WATERING_ID", plantCareInfo.WateringId);

            dbContext.Connection.Execute(
                "Plant_Care_Package.UPDATE_CARE_GUIDE",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // DELETE
        public void DELETE_CARE_GUIDE(int careId)
        {
            var parameters = new DynamicParameters();

            parameters.Add("P_CARE_ID", careId);

            dbContext.Connection.Execute(
                "Plant_Care_Package.DELETE_CARE_GUIDE",
                parameters,
                commandType: CommandType.StoredProcedure);
        }
    }
}
