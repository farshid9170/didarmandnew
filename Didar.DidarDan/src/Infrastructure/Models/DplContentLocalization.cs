using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class DplContentLocalization
{
    public Guid ContentId { get; set; }

    public int Language { get; set; }

    public string Name { get; set; } = null!;

    public virtual DplContent Content { get; set; } = null!;
}
