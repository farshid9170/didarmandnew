using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmWebForm
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public Guid BizdomainId { get; set; }

    public Guid CreatorId { get; set; }

    public DateTime RegisterDate { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public string RedirectUrl { get; set; } = null!;

    public string Fields { get; set; } = null!;

    public string ViewOptions { get; set; } = null!;

    public string TitlePrefix { get; set; } = null!;

    public short Type { get; set; }

    public string Statistics { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsDisabled { get; set; }

    public bool SmsNotifyEnabled { get; set; }

    public bool EmailNotifyEnabled { get; set; }

    public bool SmsOwnerEnabled { get; set; }

    public bool EmailOwnerEnabled { get; set; }
}
