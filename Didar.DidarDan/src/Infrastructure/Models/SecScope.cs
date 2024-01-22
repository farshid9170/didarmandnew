using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SecScope
{
    public Guid Id { get; set; }

    public virtual ICollection<SecObjectScope> SecObjectScopes { get; set; } = new List<SecObjectScope>();

    public virtual ICollection<SecUserScopeRole> SecUserScopeRoles { get; set; } = new List<SecUserScopeRole>();
}
