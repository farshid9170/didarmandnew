using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmInvoice
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid DealId { get; set; }

    public byte Type { get; set; }

    public byte PaymentType { get; set; }

    public string QuoteCode { get; set; } = null!;

    public string InvoiceCode { get; set; } = null!;

    public DateTime QuoteIssueDate { get; set; }

    public int QuoteExpirationDays { get; set; }

    public DateTime InvoiceIssueDate { get; set; }

    public long? Adjustment { get; set; }

    public string Xmldata { get; set; } = null!;

    public int BuyerType { get; set; }

    public bool IsRegistered { get; set; }

    public int IntegerQuoteCode { get; set; }

    public int IntegerInvoiceCode { get; set; }

    public byte VerifiedStatus { get; set; }

    public Guid ConfirmingUserId { get; set; }

    public string UnverifiedReason { get; set; } = null!;

    public bool? VoidInvoice { get; set; }

    public string? CustomInvoiceCode { get; set; }

    public short Status { get; set; }

    public Guid PaymentId { get; set; }

    public byte[] Rv { get; set; } = null!;

    public bool IsDeleted { get; set; }

    /// <summary>
    /// store the invoiceCode on deletion or change type to be used for next new invoice
    /// </summary>
    public int DeletedIntegerInvoiceCode { get; set; }

    public decimal? StoredFinalAdjustmentPrice { get; set; }

    public int DeletedIntegerQuoteCode { get; set; }

    public int? SourceTypeId { get; set; }

    public bool? IsMoved { get; set; }

    public virtual ICollection<CrmInvoiceItem> CrmInvoiceItems { get; set; } = new List<CrmInvoiceItem>();

    public virtual CrmDeal Deal { get; set; } = null!;
}
