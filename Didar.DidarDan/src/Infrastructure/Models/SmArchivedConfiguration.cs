using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SmArchivedConfiguration
{
    public Guid Id { get; set; }

    public Guid SiteId { get; set; }

    public string Domain { get; set; } = null!;

    public DateTime Time { get; set; }

    public string ArchivedString { get; set; } = null!;
}
