using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Repository
{
    public class Light_Requirements_Repository : ILight_Requirements_Repository
    {
        private readonly IDbContext dbContext;

        public Light_Requirements_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<LightRequirement> GET_ALL_LIGHTS()
        {
            return OracleParameters.Query<LightRequirement>(
                dbContext.Connection,
                "LIGHT_REQUIREMENTS_PACKAGE.GET_ALL_LIGHTS");
        }

        public LightRequirement? GET_LIGHT_BY_ID(int lightId)
        {
            return OracleParameters.Query<LightRequirement>(
                dbContext.Connection,
                "LIGHT_REQUIREMENTS_PACKAGE.GET_LIGHT_BY_ID",
                parameters => parameters.Add("P_LIGHT_ID", lightId, OracleDbType.Decimal))
                .FirstOrDefault();
        }

        public void CREATE_LIGHT(LightRequirement light)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "LIGHT_REQUIREMENTS_PACKAGE.CREATE_LIGHT",
                parameters => parameters.Add("P_NAME", light.Name, OracleDbType.Varchar2));
        }

        public void UPDATE_LIGHT(LightRequirement light)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "LIGHT_REQUIREMENTS_PACKAGE.UPDATE_LIGHT",
                parameters =>
                {
                    parameters.Add("P_LIGHT_ID", light.LightId, OracleDbType.Decimal);
                    parameters.Add("P_NAME", light.Name, OracleDbType.Varchar2);
                });
        }

        public void DELETE_LIGHT(int lightId)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "LIGHT_REQUIREMENTS_PACKAGE.DELETE_LIGHT",
                parameters => parameters.Add("P_LIGHT_ID", lightId, OracleDbType.Decimal));
        }
    }
}
