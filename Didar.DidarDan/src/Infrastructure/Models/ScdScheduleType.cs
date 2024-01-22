using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ScdScheduleType
{
    public Guid Id { get; set; }

    public Guid SubsystemId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Assembly { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Method { get; set; } = null!;

    public virtual ICollection<ScdScheduleInstance> ScdScheduleInstances { get; set; } = new List<ScdScheduleInstance>();
}
