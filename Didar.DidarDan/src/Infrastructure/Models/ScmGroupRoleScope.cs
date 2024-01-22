using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ScmGroupRoleScope
{
    public Guid GroupId { get; set; }

    public Guid RoleId { get; set; }

    public Guid ScopeId { get; set; }

    public virtual ScmRole Role { get; set; } = null!;

    public virtual ScmScope Scope { get; set; } = null!;
}
