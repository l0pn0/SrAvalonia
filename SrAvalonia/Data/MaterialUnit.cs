using System;
using System.Collections.Generic;

namespace SrAvalonia.Data;

public partial class MaterialUnit
{
    public int UnitId { get; set; }

    public string UnitName { get; set; } = null!;

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
