using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmDealProduct
{
    public Guid Id { get; set; }

    public Guid DealId { get; set; }

    public Guid ProductId { get; set; }

    public string ProductCode { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public decimal? UnitPrice { get; set; }

    public decimal? Quantity { get; set; }

    public decimal Discount { get; set; }

    public int TaxPercent { get; set; }

    public byte Index { get; set; }

    public decimal? FinalPrice { get; set; }

    public Guid? SaleTypeId { get; set; }

    public byte DiscountType { get; set; }

    public Guid? VariantId { get; set; }

    public int? VariantCode { get; set; }

    public string? VariantTitle { get; set; }

    public decimal DiscountPercent { get; set; }

    public Guid CreatorId { get; set; }

    public DateTime CreatedDate { get; set; }

    public Guid? EditorId { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool IsDeleted { get; set; }

    public byte[] Rv { get; set; } = null!;

    public virtual CrmDeal Deal { get; set; } = null!;
}
