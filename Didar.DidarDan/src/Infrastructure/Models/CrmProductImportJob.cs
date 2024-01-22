using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmProductImportJob
{
    public Guid Id { get; set; }

    public Guid BizDomainId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public int RowsCount { get; set; }

    public int NewCount { get; set; }

    public int UpdatedCount { get; set; }

    public int ErrorCount { get; set; }

    public string Filename { get; set; } = null!;

    public string Headers { get; set; } = null!;

    public byte Status { get; set; }

    public bool IgnoreHeader { get; set; }

    public Guid? ProductCategoryId { get; set; }

    public Guid OwnerId { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual ICollection<CrmProductImportJobDatum> CrmProductImportJobData { get; set; } = new List<CrmProductImportJobDatum>();
}
