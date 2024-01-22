using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmProductVariant
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string Title { get; set; } = null!;

    public string TitleForInvoice { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsDefault { get; set; }

    public int VariantCode { get; set; }

    public int VariantDidarId { get; set; }

    public virtual ICollection<CrmVariantPrice> CrmVariantPrices { get; set; } = new List<CrmVariantPrice>();

    public virtual CrmProduct Product { get; set; } = null!;
}
