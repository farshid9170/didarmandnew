using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PrmpropertyValue
{
    public Guid UserId { get; set; }

    public string Value { get; set; } = null!;

    public int PropertyId { get; set; }

    public virtual Prmuser User { get; set; } = null!;
}
