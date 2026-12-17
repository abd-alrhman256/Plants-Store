using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Services
{
    public class Watering_Frequencies_Service : IWatering_Frequencies_Service
    {
        private readonly IWatering_Frequencies_Repository wateringRepository;

        public Watering_Frequencies_Service(IWatering_Frequencies_Repository wateringRepository)
        {
            this.wateringRepository = wateringRepository;
        }

        public List<WateringFrequency> GET_ALL_WATERINGS()
        {
            return wateringRepository.GET_ALL_WATERINGS();
        }

        public WateringFrequency? GET_WATERING_BY_ID(int wateringId)
        {
            return wateringRepository.GET_WATERING_BY_ID(wateringId);
        }

        public void CREATE_WATERING(WateringFrequency watering)
        {
            wateringRepository.CREATE_WATERING(watering);
        }

        public void UPDATE_WATERING(WateringFrequency watering)
        {
            wateringRepository.UPDATE_WATERING(watering);
        }

        public void DELETE_WATERING(int wateringId)
        {
            try
            {
                wateringRepository.DELETE_WATERING(wateringId);
            }
            catch (OracleException exception) when (exception.Number == 20001)
            {
                throw new InvalidOperationException("Cannot delete a watering frequency that is still used.");
            }
        }
    }
}
