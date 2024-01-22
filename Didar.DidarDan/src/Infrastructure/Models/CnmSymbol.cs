using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CnmSymbol
{
    public long InsCode { get; set; }

    public string Name { get; set; } = null!;

    public string Abbr { get; set; } = null!;

    public DateTime LastUpdateTime { get; set; }
}
