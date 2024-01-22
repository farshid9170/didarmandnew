using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class InvoiceRequest
{
    public long Id { get; set; }

    public long BizdomainProviderId { get; set; }

    public Guid CreatorId { get; set; }

    public int FiscalYear { get; set; }

    public byte InvoiceType { get; set; }

    public string? InvoiceNumber { get; set; }

    public string? QuoteNumber { get; set; }

    public DateTime LastRequestDate { get; set; }

    public DateTime CreatedOn { get; set; }

    public byte ActionType { get; set; }

    public int RetryCount { get; set; }

    public byte Status { get; set; }

    public string? ErrorMessage { get; set; }
}
