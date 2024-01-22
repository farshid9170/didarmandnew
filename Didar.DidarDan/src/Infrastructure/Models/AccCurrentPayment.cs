using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccCurrentPayment
{
    public Guid PaymentId { get; set; }

    public Guid BizDomainId { get; set; }

    public int PaymentType { get; set; }

    public string PriceKey { get; set; } = null!;

    public string PackageKey { get; set; } = null!;

    public bool IsProcessed { get; set; }

    public int MaxUserCount { get; set; }

    public DateTime ExpirationDate { get; set; }

    public Guid DiscountId { get; set; }

    public bool IsCanceled { get; set; }

    public bool IsDeleted { get; set; }

    public string InvoiceInfo { get; set; } = null!;

    public int InvoiceNumber { get; set; }

    public DateTime RegisterDate { get; set; }

    public string PaymentInfo { get; set; } = null!;

    public DateTime InvoiceDate { get; set; }

    public int? PackageCode { get; set; }

    public int? PackagePriceCode { get; set; }

    public int? FiscalYear { get; set; }
}
