using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class DplContent
{
    public Guid Id { get; set; }

    public Guid SubsystemId { get; set; }

    public short? Type { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<DplContentLocalization> DplContentLocalizations { get; set; } = new List<DplContentLocalization>();

    public virtual DplSubsystem Subsystem { get; set; } = null!;
}
