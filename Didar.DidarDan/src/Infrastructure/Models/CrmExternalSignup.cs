using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmExternalSignup
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public Guid CreatorId { get; set; }

    public DateTime CreateTime { get; set; }

    public string ConfigXml { get; set; } = null!;

    public bool ShowInMobile { get; set; }

    public bool IsDeleted { get; set; }
}
