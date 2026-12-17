using FinalProject.Core.Models;

namespace FinalProject.Core.Repository
{
    public interface IWatering_Frequencies_Repository
    {
        List<WateringFrequency> GET_ALL_WATERINGS();

        WateringFrequency? GET_WATERING_BY_ID(int wateringId);

        void CREATE_WATERING(WateringFrequency watering);

        void UPDATE_WATERING(WateringFrequency watering);

        void DELETE_WATERING(int wateringId);
    }
}
