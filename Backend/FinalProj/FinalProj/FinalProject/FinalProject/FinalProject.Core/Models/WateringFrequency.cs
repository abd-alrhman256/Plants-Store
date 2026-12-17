using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class WateringFrequency
{
    public decimal WateringId { get; set; }

    public string Name { get; set; } = null!;

    public decimal? DaysInterval { get; set; }

    public virtual ICollection<PlantCareInfo> PlantCareInfos { get; set; } = new List<PlantCareInfo>();

    public virtual ICollection<PlantDetail> PlantDetails { get; set; } = new List<PlantDetail>();
}
