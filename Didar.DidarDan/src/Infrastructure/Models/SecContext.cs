using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SecContext
{
    public short SpId { get; set; }

    public Guid UserId { get; set; }

    public string ActionIds { get; set; } = null!;

    public Guid AccessRightId { get; set; }
}
