using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class DplContentSetting
{
    public Guid ContentId { get; set; }

    public string Name { get; set; } = null!;

    public string? Value { get; set; }
}
