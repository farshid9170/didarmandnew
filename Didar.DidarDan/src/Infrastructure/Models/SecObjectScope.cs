using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SecObjectScope
{
    public Guid ObjectId { get; set; }

    public Guid ScopeId { get; set; }

    public virtual SecScope Scope { get; set; } = null!;
}
