using FinalProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Core.Repository
{
    public  interface IPlant_Care_Repository
    {
        public List<PlantCareInfo> GET_ALL_CARE_GUIDES();
        public List<PlantCareInfo> GET_CARE_GUIDE_BY_TYPE(int plantTypeId);
        public List<PlantCareInfo> GET_CARE_GUIDES_BY_LIGHT(int lightId);
        public List<PlantCareInfo> GET_CARE_GUIDES_BY_WATERING(int wateringId);
        public void CREATE_CARE_GUIDE(PlantCareInfo plantCareInfo);
        public void UPDATE_CARE_GUIDE(PlantCareInfo plantCareInfo);
        public void DELETE_CARE_GUIDE(int careId);

    }
}
