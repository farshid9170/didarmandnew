using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class FusGroup
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<FusCommonUser> Users { get; set; } = new List<FusCommonUser>();
}
