using System;
using System.Collections.Generic;

namespace SrAvalonia.Data;

public partial class Materialtype
{
    public int MaterialTypeId { get; set; }

    public string MaterialTypeName { get; set; } = null!;

    public decimal LossPercent { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
