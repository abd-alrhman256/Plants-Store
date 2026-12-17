using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Services
{
    public class Light_Requirements_Service : ILight_Requirements_Service
    {
        private readonly ILight_Requirements_Repository lightRepository;

        public Light_Requirements_Service(ILight_Requirements_Repository lightRepository)
        {
            this.lightRepository = lightRepository;
        }

        public List<LightRequirement> GET_ALL_LIGHTS()
        {
            return lightRepository.GET_ALL_LIGHTS();
        }

        public LightRequirement? GET_LIGHT_BY_ID(int lightId)
        {
            return lightRepository.GET_LIGHT_BY_ID(lightId);
        }

        public void CREATE_LIGHT(LightRequirement light)
        {
            lightRepository.CREATE_LIGHT(light);
        }

        public void UPDATE_LIGHT(LightRequirement light)
        {
            lightRepository.UPDATE_LIGHT(light);
        }

        public void DELETE_LIGHT(int lightId)
        {
            try
            {
                lightRepository.DELETE_LIGHT(lightId);
            }
            catch (OracleException exception) when (exception.Number == 20001)
            {
                throw new InvalidOperationException("Cannot delete a light requirement that is still used.");
            }
        }
    }
}
