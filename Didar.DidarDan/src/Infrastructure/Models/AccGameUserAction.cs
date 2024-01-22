using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccGameUserAction
{
    public Guid Id { get; set; }

    public string ActionKey { get; set; } = null!;

    public Guid OwnerId { get; set; }

    public Guid BizDomainId { get; set; }

    public DateTime RegisterTime { get; set; }

    public int Points { get; set; }

    public bool IsBadgeAction { get; set; }

    public Guid WorkgroupId { get; set; }

    public virtual AccGameAction ActionKeyNavigation { get; set; } = null!;
}
