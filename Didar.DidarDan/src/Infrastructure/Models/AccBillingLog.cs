using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccBillingLog
{
    public Guid Id { get; set; }

    public Guid Id1 { get; set; }

    public Guid BizDomainId { get; set; }

    public DateTime TimeStamp { get; set; }

    public string PriceKey { get; set; } = null!;

    public int PriceUnitValue { get; set; }

    public int Count { get; set; }
}
