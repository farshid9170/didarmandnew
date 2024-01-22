using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmContactProduct
{
    public Guid ContactId { get; set; }

    public Guid ProductId { get; set; }

    public DateTime RegisterTime { get; set; }

    public Guid ProductCategoryId { get; set; }

    public virtual CrmProductCategory ProductCategory { get; set; } = null!;
}
