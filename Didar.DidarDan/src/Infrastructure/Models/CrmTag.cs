using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmTag
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public DateTime RegisterTime { get; set; }

    public bool IsSystemTag { get; set; }

    public string Color { get; set; } = null!;

    public virtual ICollection<CrmActivityTag> CrmActivityTags { get; set; } = new List<CrmActivityTag>();
}
