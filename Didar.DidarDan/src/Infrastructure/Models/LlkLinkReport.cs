using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LlkLinkReport
{
    public string ReporterName { get; set; } = null!;

    public string ReporterEmail { get; set; } = null!;

    public int Type { get; set; }

    public string Description { get; set; } = null!;

    public int LinkCode { get; set; }

    public DateTime RegisterDateTime { get; set; }

    public Guid Id { get; set; }
}
