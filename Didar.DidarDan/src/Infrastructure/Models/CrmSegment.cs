using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmSegment
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public Guid BizDomainId { get; set; }

    public Guid ParentId { get; set; }

    public string FontColor { get; set; } = null!;

    public string BackgroundColor { get; set; } = null!;

    public bool ShowInAddContactForm { get; set; }

    public bool ShowInAddDealForm { get; set; }

    public bool ShowInAddCaseForm { get; set; }

    public virtual ICollection<CntContact> Contacts { get; set; } = new List<CntContact>();
}
