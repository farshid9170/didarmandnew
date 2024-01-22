using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LblLabel
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string Title { get; set; } = null!;

    public string BgColor { get; set; } = null!;

    public string TextColor { get; set; } = null!;

    public short Type { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual ICollection<LblLabelObject> LblLabelObjects { get; set; } = new List<LblLabelObject>();

    public virtual ICollection<LblUserLabelSetting> LblUserLabelSettings { get; set; } = new List<LblUserLabelSetting>();
}
