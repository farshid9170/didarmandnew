using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmUsedDiscount
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public Guid UserId { get; set; }

    public Guid DiscountId { get; set; }

    public DateTime RegisterTime { get; set; }

    public bool IsDeleted { get; set; }
}
