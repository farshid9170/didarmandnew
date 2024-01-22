using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class UimportalDataXml
{
    public string UipacksXml { get; set; } = null!;

    public string ModulesData { get; set; } = null!;

    public DateTime SaveTime { get; set; }

    public string? PortalLanguages { get; set; }
}
