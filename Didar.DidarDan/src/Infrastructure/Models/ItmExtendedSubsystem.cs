using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmExtendedSubsystem
{
    public Guid SubsystemId { get; set; }

    public string AssemblyName { get; set; } = null!;

    public string TypeName { get; set; } = null!;

    public bool IsEnabled { get; set; }
}
