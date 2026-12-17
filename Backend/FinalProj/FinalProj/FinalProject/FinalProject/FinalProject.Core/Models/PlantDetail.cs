using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
namespace FinalProject.Core.Models;

public partial class PlantDetail
{
    public decimal ProductId { get; set; }

    public decimal? PlantTypeId { get; set; }

    public decimal? LightId { get; set; }

    public decimal? WateringId { get; set; }

    public string? CareInstructions { get; set; }

    public decimal? MatureHeightCm { get; set; }

    public bool? PetSafe { get; set; }

    // Product information
    public string? ProductName { get; set; }

    public string? ProductDescription { get; set; }

    public decimal? Price { get; set; }

    public string? ImageUrl { get; set; }

    // Plant type information
    public string? PlantTypeName { get; set; }

    public string? PlantTypeDescription { get; set; }

    // Light requirement information
    public string? LightName { get; set; }

    // Watering information
    public string? WateringName { get; set; }

    public decimal? DaysInterval { get; set; }

    // Relationships
    public virtual LightRequirement? Light { get; set; }

    public virtual PlantType? PlantType { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product? Product { get; set; }
    public virtual WateringFrequency? Watering { get; set; }
}