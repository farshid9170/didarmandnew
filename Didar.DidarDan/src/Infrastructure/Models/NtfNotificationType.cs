using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class NtfNotificationType
{
    public string Key { get; set; } = null!;

    public string ObjectAssembly { get; set; } = null!;

    public string ObjectClass { get; set; } = null!;

    public string ObjectProperty { get; set; } = null!;

    public Guid SubsystemId { get; set; }
}
