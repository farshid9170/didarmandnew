using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CfgLocalizedConfigurationValue
{
    public Guid SubsystemId { get; set; }

    public string Key { get; set; } = null!;

    public int Language { get; set; }

    public int Order { get; set; }

    public string Value { get; set; } = null!;

    public virtual CfgConfiguration CfgConfiguration { get; set; } = null!;
}
