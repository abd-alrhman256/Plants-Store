using FinalProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Core.Services
{
    public interface IPlant_Care_Service
    {
        public List<PlantCareInfo> GetAllPlantCare();

        public List<PlantCareInfo> GetPlantCareByType(int plantTypeId);
        public List<PlantCareInfo> GetPlantCareByLight(int lightId);
        public List<PlantCareInfo> GetPlantCareByWatering(int wateringId);
        public void CREATE_CARE_GUIDE(PlantCareInfo plantCareInfo);
        public void UPDATE_CARE_GUIDE(PlantCareInfo plantCareInfo);
        public void DELETE_CARE_GUIDE(int careGuideId);
    }
}
