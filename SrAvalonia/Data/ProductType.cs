using System;
using System.Collections.Generic;

namespace SrAvalonia.Data;

public partial class Producttype
{
    public int ProductTypeId { get; set; }

    public string ProductTypeName { get; set; } = null!;

    public decimal TypeCoefficient { get; set; }
}
