using System;
using System.Collections.Generic;

namespace SrAvalonia.Data;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = null!;

    public int SupplierTypeId { get; set; }

    public string? TaxNumber { get; set; }

    public int? Rating { get; set; }

    public DateOnly StartDate { get; set; }

    public virtual Suppliertype SupplierType { get; set; } = null!;

    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();
}
