using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SvcPackageService
{
    public Guid PackageId { get; set; }

    public Guid ServiceId { get; set; }

    public int Discount { get; set; }

    public int Quantity { get; set; }

    public virtual SvcPackage Package { get; set; } = null!;

    public virtual SvcService Service { get; set; } = null!;
}
