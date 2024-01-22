using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class PrmlocalizeProperty
{
    public string Lang { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Values { get; set; } = null!;

    public string ValidationExpression { get; set; } = null!;

    public Guid PropertyId { get; set; }

    public virtual Prmproperty Property { get; set; } = null!;
}
