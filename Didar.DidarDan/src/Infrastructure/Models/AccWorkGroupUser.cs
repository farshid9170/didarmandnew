using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccWorkGroupUser
{
    public Guid GroupId { get; set; }

    public Guid UserId { get; set; }

    public byte? IsAdmin { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public Guid BizDomainId { get; set; }

    public bool IsDefault { get; set; }

    public virtual AccWorkGroup Group { get; set; } = null!;
}
