using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class PlantType
{
    public decimal PlantTypeId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual PlantCareInfo? PlantCareInfo { get; set; }

    public virtual ICollection<PlantDetail> PlantDetails { get; set; } = new List<PlantDetail>();
}
