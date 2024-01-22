using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CntSource
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public bool IsOpen { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual ICollection<CntSourceCost> CntSourceCosts { get; set; } = new List<CntSourceCost>();
}
