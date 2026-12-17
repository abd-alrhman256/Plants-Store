namespace FinalProject.Core.DTO
{
    public class CartItemResponse
    {
        public decimal ProductId { get; set; }

        public string Name { get; set; }

        public string ImageUrl { get; set; }

        public decimal Price { get; set; }

        public decimal Quantity { get; set; }

        public decimal LineTotal { get; set; }

        public decimal Stock { get; set; }

        public decimal IsAvailable { get; set; }
    }
}