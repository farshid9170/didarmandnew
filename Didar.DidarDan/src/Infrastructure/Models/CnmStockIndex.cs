using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CnmStockIndex
{
    public long Code { get; set; }

    public DateTime Time { get; set; }

    public double Value { get; set; }
}
