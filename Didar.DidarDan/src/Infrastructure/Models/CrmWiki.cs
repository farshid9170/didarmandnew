using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmWiki
{
    public Guid Id { get; set; }

    public Guid? BizDomainId { get; set; }

    public string Question { get; set; } = null!;

    public string Answer { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public Guid CreatorId { get; set; }

    public Guid EditorId { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public virtual AccBizDomain? BizDomain { get; set; }
}
