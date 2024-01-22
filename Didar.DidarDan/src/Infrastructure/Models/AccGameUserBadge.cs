using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccGameUserBadge
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid OwnerId { get; set; }

    public string ActionKey { get; set; } = null!;

    public int Count { get; set; }

    public int DoneCount { get; set; }

    public Guid WorkgroupId { get; set; }

    public virtual AccGameAction ActionKeyNavigation { get; set; } = null!;
}
