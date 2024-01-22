using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccWorkGroup
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Guid BizDomainId { get; set; }

    public virtual ICollection<AccWorkGroupUser> AccWorkGroupUsers { get; set; } = new List<AccWorkGroupUser>();

    public virtual AccBizDomain BizDomain { get; set; } = null!;
}
