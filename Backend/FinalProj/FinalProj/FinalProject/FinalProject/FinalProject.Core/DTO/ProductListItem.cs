namespace FinalProject.Core.DTO
{
    public class ProductListItem
    {
        public decimal ProductId { get; set; }

        public decimal CategoryId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public decimal? Price { get; set; }

        public string? ImageUrl { get; set; }

        public bool? IsPlant { get; set; }

        public bool? IsFeatured { get; set; }

        public bool? IsActive { get; set; }

        public string? CategoryName { get; set; }

        public decimal? PlantTypeId { get; set; }

        public string? PlantTypeName { get; set; }

        public decimal? LightId { get; set; }

        public string? LightName { get; set; }

        public decimal? WateringId { get; set; }

        public string? WateringName { get; set; }

        public string? CareInstructions { get; set; }

        public decimal? MatureHeightCm { get; set; }

        public bool? PetSafe { get; set; }

        public decimal Quantity { get; set; }

        public decimal IsAvailable { get; set; }
    }
}
