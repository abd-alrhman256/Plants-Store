using FinalProject.Core.Models;

namespace FinalProject.Core.Repository
{
    public interface IInventory_Repository
    {
        List<Inventory> GET_ALL_INVENTORY();

        Inventory? GET_INVENTORY_BY_PRODUCT_ID(int productId);

        void CREATE_INVENTORY(Inventory inventory);

        void UPDATE_INVENTORY(Inventory inventory);

        void DELETE_INVENTORY(int inventoryId);
    }
}
