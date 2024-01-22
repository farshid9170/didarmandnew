using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmPush
{
    public Guid Id { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime ExpirationTime { get; set; }

    public string Title { get; set; } = null!;

    public string Body { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public Guid BizdomainId { get; set; }

    public Guid SessionId { get; set; }

    public Guid UserId { get; set; }
}
