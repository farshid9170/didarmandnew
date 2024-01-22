using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccLastUserSelection
{
    public Guid UserId { get; set; }

    public Guid BizDomainId { get; set; }

    public string Key { get; set; } = null!;

    public string SelectedItemsXml { get; set; } = null!;

    public virtual AccBizDomain BizDomain { get; set; } = null!;
}
