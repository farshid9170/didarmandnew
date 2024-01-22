using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SecUserScopeRole
{
    public Guid UserId { get; set; }

    public Guid ScopeId { get; set; }

    public Guid RoleId { get; set; }

    public virtual SecRole Role { get; set; } = null!;

    public virtual SecScope Scope { get; set; } = null!;
}
