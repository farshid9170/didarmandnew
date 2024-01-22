using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SmsNumber
{
    public string Number { get; set; } = null!;

    public bool IsSpecial { get; set; }

    public bool IsSold { get; set; }

    public int Price { get; set; }

    public Guid BizDomainId { get; set; }

    public bool IsDefault { get; set; }

    public DateTime LastCheckForIncomingTime { get; set; }

    public bool IsActive { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;
}
