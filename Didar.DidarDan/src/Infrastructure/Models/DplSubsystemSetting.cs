using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class DplSubsystemSetting
{
    public Guid SubsystemId { get; set; }

    public string Name { get; set; } = null!;

    public string? Value { get; set; }
}
