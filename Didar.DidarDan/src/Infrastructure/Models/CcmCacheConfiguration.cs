using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CcmCacheConfiguration
{
    public Guid SubsystemId { get; set; }

    public int CacheType { get; set; }

    public string Name { get; set; } = null!;

    public int Policy { get; set; }

    public int MaximumObjectsInRam { get; set; }
}
