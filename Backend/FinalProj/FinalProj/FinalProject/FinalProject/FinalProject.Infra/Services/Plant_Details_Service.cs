
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using System.Collections.Generic;

namespace FinalProject.Infra.Services
{
    public class Plant_Details_Service : IPlant_Details_Service
    {
        private readonly IPlant_Details_Repository plantDetailsRepository;

        public Plant_Details_Service(
            IPlant_Details_Repository plantDetailsRepository)
        {
            this.plantDetailsRepository = plantDetailsRepository;
        }

        public List<PlantDetail> GET_PLANT_DETAILS()
        {
            return plantDetailsRepository.GET_PLANT_DETAILS();
        }

        public List<PlantDetail> GET_PLANT_DETAILS_BY_PRODUCT_ID(int productId)
        {
            return plantDetailsRepository.GET_PLANT_DETAILS_BY_PRODUCT_ID(productId);
        }

        public void ADD_PLANT_DETAILS(int productId, int plantTypeId)
        {
            plantDetailsRepository.ADD_PLANT_DETAILS(productId, plantTypeId);
        }

        public void UPDATE_PLANT_DETAILS(int productId, int plantTypeId)
        {
            plantDetailsRepository.UPDATE_PLANT_DETAILS(productId, plantTypeId);
        }

        public void DELETE_PLANT_DETAILS(int productId)
        {
            plantDetailsRepository.DELETE_PLANT_DETAILS(productId);
        }
    }
}
