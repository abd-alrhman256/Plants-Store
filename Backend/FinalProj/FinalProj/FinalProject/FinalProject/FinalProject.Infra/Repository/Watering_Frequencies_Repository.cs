using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Repository
{
    public class Watering_Frequencies_Repository : IWatering_Frequencies_Repository
    {
        private readonly IDbContext dbContext;

        public Watering_Frequencies_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<WateringFrequency> GET_ALL_WATERINGS()
        {
            return OracleParameters.Query<WateringFrequency>(
                dbContext.Connection,
                "WATERING_FREQUENCIES_PACKAGE.GET_ALL_WATERINGS");
        }

        public WateringFrequency? GET_WATERING_BY_ID(int wateringId)
        {
            return OracleParameters.Query<WateringFrequency>(
                dbContext.Connection,
                "WATERING_FREQUENCIES_PACKAGE.GET_WATERING_BY_ID",
                parameters => parameters.Add("P_WATERING_ID", wateringId, OracleDbType.Decimal))
                .FirstOrDefault();
        }

        public void CREATE_WATERING(WateringFrequency watering)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "WATERING_FREQUENCIES_PACKAGE.CREATE_WATERING",
                parameters =>
                {
                    parameters.Add("P_NAME", watering.Name, OracleDbType.Varchar2);
                    parameters.Add("P_DAYS_INTERVAL", watering.DaysInterval, OracleDbType.Decimal);
                });
        }

        public void UPDATE_WATERING(WateringFrequency watering)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "WATERING_FREQUENCIES_PACKAGE.UPDATE_WATERING",
                parameters =>
                {
                    parameters.Add("P_WATERING_ID", watering.WateringId, OracleDbType.Decimal);
                    parameters.Add("P_NAME", watering.Name, OracleDbType.Varchar2);
                    parameters.Add("P_DAYS_INTERVAL", watering.DaysInterval, OracleDbType.Decimal);
                });
        }

        public void DELETE_WATERING(int wateringId)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "WATERING_FREQUENCIES_PACKAGE.DELETE_WATERING",
                parameters => parameters.Add("P_WATERING_ID", wateringId, OracleDbType.Decimal));
        }
    }
}
