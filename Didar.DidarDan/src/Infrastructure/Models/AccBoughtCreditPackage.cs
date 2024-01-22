using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccBoughtCreditPackage
{
    public Guid PaymentId { get; set; }

    public Guid UserId { get; set; }

    public Guid BizDomainId { get; set; }

    public string CreditPackageKey { get; set; } = null!;

    public DateTime RegisterTime { get; set; }

    public bool IsVerified { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;
}
