using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infra.Services
{
    public  class Plant_Types_Service : IPlant_Types_Service
    {
        private readonly IPlant_Types_Repository plantTypesRepository;
        public Plant_Types_Service(IPlant_Types_Repository _plantTypesRepository)
        {
            plantTypesRepository = _plantTypesRepository;
        }

        public List<PlantType> GET_ALL_PLANT_TYPES()
        {
            return plantTypesRepository.GET_ALL_PLANT_TYPES();
        }

        public void CREATE_PLANT_TYPE(PlantType plantType)
        {
            plantTypesRepository.CREATE_PLANT_TYPE(plantType);
        }

        public void UPDATE_PLANT_TYPE(PlantType plantType)
        {
            plantTypesRepository.UPDATE_PLANT_TYPE(plantType);
        }

        public void DELETE_PLANT_TYPE(int plantTypeId)
        {
            try
            {
                plantTypesRepository.DELETE_PLANT_TYPE(plantTypeId);
            }
            catch (OracleException exception) when (exception.Number == 20001)
            {
                throw new InvalidOperationException("Cannot delete a plant type that still has products.");
            }
        }

        public PlantType GET_PLANT_TYPE_BY_ID(int plantTypeId)
        {
            return plantTypesRepository.GET_PLANT_TYPE_BY_ID(plantTypeId);
        }

    }
}
