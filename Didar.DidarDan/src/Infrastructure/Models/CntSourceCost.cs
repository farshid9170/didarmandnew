using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CntSourceCost
{
    public Guid Id { get; set; }

    public Guid SourceId { get; set; }

    public DateTime RegisterTime { get; set; }

    public long Value { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual CntSource Source { get; set; } = null!;
}
