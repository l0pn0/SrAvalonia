using System;
using System.Collections.Generic;

namespace SrAvalonia.Data;

public partial class Material
{
    public int MaterialId { get; set; }

    public string MaterialName { get; set; } = null!;

    public int MaterialTypeId { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? StockQuantity { get; set; }

    public decimal? MinQuantity { get; set; }

    public decimal? PackageQuantity { get; set; }

    public int UnitId { get; set; }

    public virtual Materialtype MaterialType { get; set; } = null!;

    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();

    public virtual MaterialUnit Unit { get; set; } = null!;
}
