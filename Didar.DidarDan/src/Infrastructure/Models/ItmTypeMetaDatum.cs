using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmTypeMetaDatum
{
    public Guid TypeId { get; set; }

    public string AssemblyName { get; set; } = null!;

    public string TypeName { get; set; } = null!;
}
