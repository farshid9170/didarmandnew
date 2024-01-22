using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmCurrency
{
    public long Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public string Code { get; set; } = null!;

    public bool IsDefault { get; set; }

    public decimal ConversionRate { get; set; }

    public bool IsActive { get; set; }

    public bool IsSystemDefault { get; set; }

    public byte DecimalNumber { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<CrmCurrencyLog> CrmCurrencyLogs { get; set; } = new List<CrmCurrencyLog>();

    public virtual ICollection<CrmDeal> CrmDeals { get; set; } = new List<CrmDeal>();

    public virtual ICollection<CrmProductPrice> CrmProductPrices { get; set; } = new List<CrmProductPrice>();

    public virtual ICollection<CrmVariantPrice> CrmVariantPrices { get; set; } = new List<CrmVariantPrice>();
}
