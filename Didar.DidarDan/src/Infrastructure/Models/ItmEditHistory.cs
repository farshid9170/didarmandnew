using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmEditHistory
{
    public Guid Id { get; set; }

    public Guid ItemId { get; set; }

    public Guid UserId { get; set; }

    public string Action { get; set; } = null!;

    public DateTime UpdateTime { get; set; }
}
