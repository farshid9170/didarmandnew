using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BizdomainProvider
{
    public long Id { get; set; }

    public Guid BizDomainId { get; set; }

    public byte ProviderType { get; set; }

    public bool IsActive { get; set; }

    public string ProviderProxySettingsJson { get; set; } = null!;

    public byte Version { get; set; }

    public virtual ICollection<InvoiceSummary> InvoiceSummaries { get; set; } = new List<InvoiceSummary>();
}
