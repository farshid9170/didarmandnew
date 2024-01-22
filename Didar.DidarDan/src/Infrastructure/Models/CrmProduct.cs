using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmProduct
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public string TitleForInvoice { get; set; } = null!;

    public double? ProfitMargin { get; set; }

    public Guid ProductCategoryId { get; set; }

    public byte VisibilityType { get; set; }

    public bool IsDeleted { get; set; }

    public string Fields { get; set; } = null!;

    public bool IsActive { get; set; }

    public int DidarId { get; set; }

    public virtual ICollection<CrmProductPrice> CrmProductPrices { get; set; } = new List<CrmProductPrice>();

    public virtual ICollection<CrmProductVariant> CrmProductVariants { get; set; } = new List<CrmProductVariant>();
}
