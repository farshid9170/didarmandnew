using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CfgLocalizedConfiguration
{
    public Guid SubsystemId { get; set; }

    public string Key { get; set; } = null!;

    public int Language { get; set; }

    public string Title { get; set; } = null!;

    public string DefaultValue { get; set; } = null!;

    public string GroupName { get; set; } = null!;

    public virtual CfgConfiguration CfgConfiguration { get; set; } = null!;
}
