
using FinalProject.Core.Models;
using System.Collections.Generic;

namespace FinalProject.Core.Services
{
    public interface IPlant_Details_Service
    {
        List<PlantDetail> GET_PLANT_DETAILS();

        List<PlantDetail> GET_PLANT_DETAILS_BY_PRODUCT_ID(int productId);

        void ADD_PLANT_DETAILS(int productId, int plantTypeId);

        void UPDATE_PLANT_DETAILS(int productId, int plantTypeId);

        void DELETE_PLANT_DETAILS(int productId);
    }
}
