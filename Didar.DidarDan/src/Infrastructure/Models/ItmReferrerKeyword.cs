using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmReferrerKeyword
{
    public Guid Id { get; set; }

    public string Keyword { get; set; } = null!;

    public DateTime LastReferTime { get; set; }
}
