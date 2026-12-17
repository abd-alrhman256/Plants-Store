using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infra.Services
{
    public class Plant_Care_Service: IPlant_Care_Service
    {
        private readonly IPlant_Care_Repository plantCareRepository;
        public Plant_Care_Service(IPlant_Care_Repository _plantCareRepository)
        {
            plantCareRepository = _plantCareRepository;
        }

        public List<PlantCareInfo> GetAllPlantCare()
        {
            return plantCareRepository.GET_ALL_CARE_GUIDES();
        }
        public List<PlantCareInfo> GetPlantCareByType(int plantTypeId)
        {
            return plantCareRepository.GET_CARE_GUIDE_BY_TYPE(plantTypeId);
        }
        public List<PlantCareInfo> GetPlantCareByLight(int lightId)
        {
            return plantCareRepository.GET_CARE_GUIDES_BY_LIGHT(lightId);
        }
        public List<PlantCareInfo> GetPlantCareByWatering(int wateringId)
        {
            return plantCareRepository.GET_CARE_GUIDES_BY_WATERING(wateringId);
        }
        public void CREATE_CARE_GUIDE(PlantCareInfo plantCareInfo)
        {
            plantCareRepository.CREATE_CARE_GUIDE(plantCareInfo);
        }
        public void UPDATE_CARE_GUIDE(PlantCareInfo plantCareInfo)
        {
            plantCareRepository.UPDATE_CARE_GUIDE(plantCareInfo);
        }
        public void DELETE_CARE_GUIDE(int careGuideId)
        {
            plantCareRepository.DELETE_CARE_GUIDE(careGuideId);
        }
    }
}
