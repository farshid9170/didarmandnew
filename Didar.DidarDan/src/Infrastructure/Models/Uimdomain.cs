using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Uimdomain
{
    public Guid Id { get; set; }

    public string Domain { get; set; } = null!;

    public Guid SiteId { get; set; }

    public virtual Uimsite Site { get; set; } = null!;
}
