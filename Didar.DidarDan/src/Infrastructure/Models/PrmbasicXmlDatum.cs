using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PrmbasicXmlDatum
{
    public string JobsXml { get; set; } = null!;

    public string FormSettingXml { get; set; } = null!;

    public string LocationXml { get; set; } = null!;

    public DateTime UpdateTime { get; set; }

    public string? CustomSettings { get; set; }

    public string? ManagementSettingsXml { get; set; }
}
