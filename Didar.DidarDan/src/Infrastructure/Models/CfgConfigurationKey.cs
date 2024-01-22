using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CfgConfigurationKey
{
    public Guid SubsystemId { get; set; }

    public string Key { get; set; } = null!;

    public int Scope { get; set; }

    public Guid SiteId { get; set; }

    public Guid UserId { get; set; }

    public bool ReadOnly { get; set; }

    public string Value { get; set; } = null!;

    public Guid BizDomainId { get; set; }
}
