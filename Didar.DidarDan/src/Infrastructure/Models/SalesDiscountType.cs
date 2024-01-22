using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SalesDiscountType
{
    public Guid Id { get; set; }

    public double Discount { get; set; }

    public string Title { get; set; } = null!;

    public Guid BizdomainId { get; set; }

    public Guid OwnerId { get; set; }

    public bool IsVisible { get; set; }
}
