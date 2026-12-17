
using FinalProject.Core.DTO;
using FinalProject.Core.IService;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using System.Collections.Generic;

namespace FinalProject.Infra.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository cartRepository;

        public CartService(ICartRepository cartRepository)
        {
            this.cartRepository = cartRepository;
        }

        public CartOperationResult AddItem(
            int customerId,
            int productId,
            int quantity)
        {
            return cartRepository.AddItem(
                customerId,
                productId,
                quantity
            );
        }

        public CartOperationResult SetQuantity(
            int customerId,
            int productId,
            int quantity)
        {
            return cartRepository.SetQuantity(
                customerId,
                productId,
                quantity
            );
        }

        public CartOperationResult RemoveItem(
            int customerId,
            int productId)
        {
            return cartRepository.RemoveItem(
                customerId,
                productId
            );
        }

        public CartOperationResult ClearCart(int customerId)
        {
            return cartRepository.ClearCart(customerId);
        }

        public List<CartItemResponse> GetCart(int customerId)
        {
            return cartRepository.GetCart(customerId);
        }

        public decimal GetCartTotal(int customerId)
        {
            return cartRepository.GetCartTotal(customerId);
        }

        public decimal GetCartCount(int customerId)
        {
            return cartRepository.GetCartCount(customerId);
        }
    }
}
