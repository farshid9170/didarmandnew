using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmVariantPrice
{
    public long Id { get; set; }

    public Guid VariantId { get; set; }

    public long CurrencyId { get; set; }

    public decimal Price { get; set; }

    public bool IsDeleted { get; set; }

    public virtual CrmCurrency Currency { get; set; } = null!;

    public virtual CrmProductVariant Variant { get; set; } = null!;
}
