using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LblLabelObject
{
    public Guid LabelId { get; set; }

    public Guid ObjectId { get; set; }

    public short Type { get; set; }

    public virtual LblLabel Label { get; set; } = null!;
}
