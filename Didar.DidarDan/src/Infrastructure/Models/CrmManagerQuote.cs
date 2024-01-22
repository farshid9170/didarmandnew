using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmManagerQuote
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Quote { get; set; } = null!;

    public Guid CreatorId { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual ICollection<CrmManagerQuoteReceiver> CrmManagerQuoteReceivers { get; set; } = new List<CrmManagerQuoteReceiver>();
}
