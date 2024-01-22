using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmImport
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public Guid UserId { get; set; }

    public string Types { get; set; } = null!;

    public short Status { get; set; }

    public DateTime RegisterDate { get; set; }

    public DateTime CompletedDate { get; set; }

    public int NewCount { get; set; }

    public int EditCount { get; set; }

    public int ErrorCount { get; set; }

    public int RowsCount { get; set; }

    public virtual CrmImportPricingInfo? CrmImportPricingInfo { get; set; }
}
