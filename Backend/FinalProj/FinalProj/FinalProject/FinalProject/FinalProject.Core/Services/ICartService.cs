using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Core.IService
{
    public interface ICartService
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