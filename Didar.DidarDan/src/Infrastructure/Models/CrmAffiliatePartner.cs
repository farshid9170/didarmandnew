using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmAffiliatePartner
{
    public Guid UserId { get; set; }

    public string Code { get; set; } = null!;

    public bool IsActive { get; set; }

    public string BankAccount { get; set; } = null!;

    public int DefaultCommission { get; set; }

    public int? CustomerCount { get; set; }

    public int? PaidCustomerCount { get; set; }

    public Guid? OwnerId { get; set; }

    public bool DontFollowUp { get; set; }

    public string AccountName { get; set; } = null!;

    public bool RegisterNotify { get; set; }

    public bool WithdrewNotify { get; set; }

    public int PartnerType { get; set; }

    public bool PayoutRequestInProgress { get; set; }
}
