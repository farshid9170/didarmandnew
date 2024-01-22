using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class UimmenuXml
{
    public string SiteDomain { get; set; } = null!;

    public string MenuName { get; set; } = null!;

    public string MenuDataXml { get; set; } = null!;

    public int MenuId { get; set; }
}
