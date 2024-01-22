using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmActivityTag
{
    public Guid Id { get; set; }

    public Guid ActivityId { get; set; }

    public Guid TagId { get; set; }

    public byte[] Rv { get; set; } = null!;

    public virtual CrmTag Tag { get; set; } = null!;
}
