using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SecRole
{
    public Guid Id { get; set; }

    public virtual ICollection<SecUserScopeRole> SecUserScopeRoles { get; set; } = new List<SecUserScopeRole>();

    public virtual ICollection<SecAction> Actions { get; set; } = new List<SecAction>();
}
