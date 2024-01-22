using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccGameAction
{
    public string Key { get; set; } = null!;

    public string Title { get; set; } = null!;

    public short Category { get; set; }

    public int Points { get; set; }

    public string BadgeTitle { get; set; } = null!;

    public int BadgeActionCount { get; set; }

    public virtual ICollection<AccGameUserAction> AccGameUserActions { get; set; } = new List<AccGameUserAction>();

    public virtual ICollection<AccGameUserBadge> AccGameUserBadges { get; set; } = new List<AccGameUserBadge>();
}
