using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class PlantCareInfo
{
    public decimal CareId { get; set; }

    public decimal PlantTypeId { get; set; }

    public string Title { get; set; } = null!;

    public string Instructions { get; set; } = null!;

    public decimal? LightId { get; set; }

    public decimal? WateringId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual LightRequirement? Light { get; set; }

    public virtual PlantType? PlantType { get; set; } 

    public virtual WateringFrequency? Watering { get; set; }
}
