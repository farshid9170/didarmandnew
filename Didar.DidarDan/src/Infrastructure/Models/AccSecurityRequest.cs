using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccSecurityRequest
{
    public Guid RequestId { get; set; }

    public Guid UserId { get; set; }

    public DateTime RegisterTime { get; set; }

    public string OldUserName { get; set; } = null!;

    public string Parameter { get; set; } = null!;

    public virtual Prmuser User { get; set; } = null!;
}
