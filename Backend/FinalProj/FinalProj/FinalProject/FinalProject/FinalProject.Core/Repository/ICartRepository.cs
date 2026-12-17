
using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using System.Collections.Generic;

namespace FinalProject.Core.Repository
{
    public interface ICartRepository
    {
        CartOperationResult AddItem(int customerId, int productId, int quantity);

        CartOperationResult SetQuantity(int customerId, int productId, int quantity);

        CartOperationResult RemoveItem(int customerId, int productId);

        CartOperationResult ClearCart(int customerId);

        List<CartItemResponse> GetCart(int customerId);

        decimal GetCartTotal(int customerId);

        decimal GetCartCount(int customerId);
    }
}
