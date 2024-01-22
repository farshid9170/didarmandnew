using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ScmRole
{
    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool IsBuiltIn { get; set; }

    public Guid Id { get; set; }

    public bool IsAssignable { get; set; }

    public virtual ICollection<ScmGroupRoleScope> ScmGroupRoleScopes { get; set; } = new List<ScmGroupRoleScope>();

    public virtual ICollection<ScmUserRoleScope> ScmUserRoleScopes { get; set; } = new List<ScmUserRoleScope>();

    public virtual ICollection<SecAction> Actions { get; set; } = new List<SecAction>();

    public virtual ICollection<ScmRole> Parents { get; set; } = new List<ScmRole>();

    public virtual ICollection<ScmRole> Roles { get; set; } = new List<ScmRole>();
}
