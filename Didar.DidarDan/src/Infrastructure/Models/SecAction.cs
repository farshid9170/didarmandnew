using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SecAction
{
    public Guid Id { get; set; }

    public Guid SubsystemId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<SecAccessRight> AccessRights { get; set; } = new List<SecAccessRight>();

    public virtual ICollection<ScmRole> Roles { get; set; } = new List<ScmRole>();

    public virtual ICollection<SecRole> RolesNavigation { get; set; } = new List<SecRole>();
}
