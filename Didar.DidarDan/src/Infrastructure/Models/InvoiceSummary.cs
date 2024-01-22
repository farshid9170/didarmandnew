using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class InvoiceSummary
{
    public long Id { get; set; }

    public Guid BizDomainId { get; set; }

    public long BizdomainProviderId { get; set; }

    public Guid DealId { get; set; }

    public decimal FinalPrice { get; set; }

    public long Adjustment { get; set; }

    public decimal FinalAdjustmentPrice { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid CreatorId { get; set; }

    public string ThirdPartyInvoiceId { get; set; } = null!;

    public string? InvoiceNumber { get; set; }

    public string? InvoiceFormattedNumber { get; set; }

    public string? QuoteNumber { get; set; }

    public string? QuoteFormattedNumber { get; set; }

    public byte InvoiceType { get; set; }

    public int FiscalYear { get; set; }

    public long CurrencyId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsCanceled { get; set; }

    public DateTime? IssueDate { get; set; }

    public virtual BizdomainProvider BizdomainProvider { get; set; } = null!;
}
