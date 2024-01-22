using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PayMerchantLocalize
{
    public Guid MerchantId { get; set; }

    public int Language { get; set; }

    public string Title { get; set; } = null!;

    public string Logourl { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual PayMerchant Merchant { get; set; } = null!;
}
