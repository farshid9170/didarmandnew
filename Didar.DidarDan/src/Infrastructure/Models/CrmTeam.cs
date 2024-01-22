using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmTeam
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool Disabled { get; set; }

    public Guid OwnerId { get; set; }
}
