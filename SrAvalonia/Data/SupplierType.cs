using System;
using System.Collections.Generic;

namespace SrAvalonia.Data;

public partial class Suppliertype
{
    public int SupplierTypeId { get; set; }

    public string SupplierTypeName { get; set; } = null!;

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
