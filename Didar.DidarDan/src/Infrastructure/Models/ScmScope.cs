using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ScmScope
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Guid ParentId { get; set; }

    public string HierarchyId { get; set; } = null!;

    public bool IsBuiltIn { get; set; }

    public virtual ICollection<ScmScope> InverseParent { get; set; } = new List<ScmScope>();

    public virtual ScmScope Parent { get; set; } = null!;

    public virtual ICollection<ScmGroupRoleScope> ScmGroupRoleScopes { get; set; } = new List<ScmGroupRoleScope>();

    public virtual ICollection<ScmUserRoleScope> ScmUserRoleScopes { get; set; } = new List<ScmUserRoleScope>();
}
