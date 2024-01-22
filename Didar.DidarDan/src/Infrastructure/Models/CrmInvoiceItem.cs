using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmInvoiceItem
{
    public Guid Id { get; set; }

    public Guid InvoiceId { get; set; }

    public Guid ProductId { get; set; }

    public string ProductCode { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public double? Quantity { get; set; }

    public decimal Discount { get; set; }

    public int? SourceTypeId { get; set; }

    public int TaxPercent { get; set; }

    public byte ItemNumber { get; set; }

    public decimal? TotalPrice { get; set; }

    public byte[] Rv { get; set; } = null!;

    public Guid SaleTypeId { get; set; }

    public Guid? VariantId { get; set; }

    public string? TitleForInvoice { get; set; }

    public int? VariantCode { get; set; }

    public string? VariantTitle { get; set; }

    public decimal DiscountPercent { get; set; }

    public virtual CrmInvoice Invoice { get; set; } = null!;
}
