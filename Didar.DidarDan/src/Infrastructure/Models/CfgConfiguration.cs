using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CfgConfiguration
{
    public Guid SubsystemId { get; set; }

    public string Key { get; set; } = null!;

    public int Scopes { get; set; }

    public int ResultType { get; set; }

    public bool IsLicensedConfiguration { get; set; }

    public bool ReadOnly { get; set; }

    public string UniqueUserControlName { get; set; } = null!;

    public virtual ICollection<CfgLocalizedConfigurationValue> CfgLocalizedConfigurationValues { get; set; } = new List<CfgLocalizedConfigurationValue>();

    public virtual ICollection<CfgLocalizedConfiguration> CfgLocalizedConfigurations { get; set; } = new List<CfgLocalizedConfiguration>();
}
