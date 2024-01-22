using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SecAccessRight
{
    public Guid Id { get; set; }

    public string DisplayName { get; set; } = null!;

    public Guid SubsystemId { get; set; }

    public string StoredProcedure { get; set; } = null!;

    public virtual ICollection<SecAction> Actions { get; set; } = new List<SecAction>();
}
