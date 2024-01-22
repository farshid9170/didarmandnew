using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class DplSubsystem
{
    public Guid SubsystemId { get; set; }

    public string Prefix { get; set; } = null!;

    public string? Name { get; set; }

    public short? Type { get; set; }

    public virtual ICollection<DplContent> DplContents { get; set; } = new List<DplContent>();

    public virtual ICollection<DplSubsystemLocalization> DplSubsystemLocalizations { get; set; } = new List<DplSubsystemLocalization>();
}
