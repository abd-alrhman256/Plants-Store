using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;

namespace FinalProject.Infra.Services
{
    public class Inventory_Service : IInventory_Service
    {
        private readonly IInventory_Repository inventoryRepository;

        public Inventory_Service(IInventory_Repository inventoryRepository)
        {
            this.inventoryRepository = inventoryRepository;
        }

        public List<Inventory> GET_ALL_INVENTORY()
        {
            return inventoryRepository.GET_ALL_INVENTORY();
        }

        public Inventory? GET_INVENTORY_BY_PRODUCT_ID(int productId)
        {
            return inventoryRepository.GET_INVENTORY_BY_PRODUCT_ID(productId);
        }

        public void CREATE_INVENTORY(Inventory inventory)
        {
            inventoryRepository.CREATE_INVENTORY(inventory);
        }

        public void UPDATE_INVENTORY(Inventory inventory)
        {
            inventoryRepository.UPDATE_INVENTORY(inventory);
        }

        public void DELETE_INVENTORY(int inventoryId)
        {
            inventoryRepository.DELETE_INVENTORY(inventoryId);
        }
    }
}
