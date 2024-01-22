using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SecApiKey
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public Guid PermissionId { get; set; }

    public Guid CreatorId { get; set; }

    public string ApiKeyHash { get; set; } = null!;

    public bool IsDisabled { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime LastAccessTime { get; set; }
}
