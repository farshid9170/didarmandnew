using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BizDomainEventLog
{
    public long Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid OwnerId { get; set; }

    public DateOnly Date { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Guid CreatorId { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual Prmuser Owner { get; set; } = null!;
}
