using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CntCustomView
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid CreatorId { get; set; }

    public DateTime RegisterTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public string Title { get; set; } = null!;

    public string ConfigXml { get; set; } = null!;
}
