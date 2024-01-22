using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class DplSubsystemLocalization
{
    public Guid SubsystemId { get; set; }

    public int Language { get; set; }

    public string Name { get; set; } = null!;

    public virtual DplSubsystem Subsystem { get; set; } = null!;
}
