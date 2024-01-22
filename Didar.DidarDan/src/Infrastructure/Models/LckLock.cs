using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LckLock
{
    public string Key { get; set; } = null!;

    public Guid SessionId { get; set; }

    public int Count { get; set; }

    public DateTime LastVisit { get; set; }

    public string Title { get; set; } = null!;

    public Guid SubsystemId { get; set; }

    public string Info { get; set; } = null!;
}
