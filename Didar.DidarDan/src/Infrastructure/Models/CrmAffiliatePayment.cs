using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmAffiliatePayment
{
    public Guid Id { get; set; }

    public Guid AffiliateId { get; set; }

    public Guid BizDomainId { get; set; }

    public DateTime PaymentDate { get; set; }

    public long Amount { get; set; }

    public int Action { get; set; }

    public int CommissionPercent { get; set; }

    public long? Commission { get; set; }

    public string Description { get; set; } = null!;

    public DateTime PayableDate { get; set; }

    public bool IsDeleted { get; set; }

    public Guid UserId { get; set; }
}
