using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccBilling
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public DateOnly TimeStamp { get; set; }

    public string PriceKey { get; set; } = null!;

    public int PriceUnitValue { get; set; }

    public int Count { get; set; }

    public int? TotalValue { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;
}
