using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class LightRequirement
{
    public decimal LightId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<PlantCareInfo> PlantCareInfos { get; set; } = new List<PlantCareInfo>();

    public virtual ICollection<PlantDetail> PlantDetails { get; set; } = new List<PlantDetail>();
}
