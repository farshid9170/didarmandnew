using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmProductCategory
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public string Title { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public virtual ICollection<CrmContactProduct> CrmContactProducts { get; set; } = new List<CrmContactProduct>();
}
