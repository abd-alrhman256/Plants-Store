using FinalProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Core.Repository
{
    public interface IPlant_Types_Repository
    {
        public List<PlantType> GET_ALL_PLANT_TYPES();
        public void CREATE_PLANT_TYPE(PlantType plantType);
        public void UPDATE_PLANT_TYPE(PlantType plantType);
        public void DELETE_PLANT_TYPE(int plantTypeId);
        public PlantType GET_PLANT_TYPE_BY_ID(int plantTypeId);

    }
}
