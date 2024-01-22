using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmAffiliatePaymentAttachment
{
    public Guid Id { get; set; }

    public Guid PaymentId { get; set; }

    public string Title { get; set; } = null!;

    public long Length { get; set; }

    public bool IsLocal { get; set; }
}
