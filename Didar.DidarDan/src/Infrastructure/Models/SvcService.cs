using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SvcService
{
    public Guid Id { get; set; }

    public string Key { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int Price { get; set; }

    public string Type { get; set; } = null!;

    public virtual ICollection<SvcPackageService> SvcPackageServices { get; set; } = new List<SvcPackageService>();

    public virtual ICollection<SvcUserBoughtService> SvcUserBoughtServices { get; set; } = new List<SvcUserBoughtService>();
}
