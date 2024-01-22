using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class UimdomainAlias
{
    public Guid Id { get; set; }

    public string Alias { get; set; } = null!;

    public string Domain { get; set; } = null!;
}
