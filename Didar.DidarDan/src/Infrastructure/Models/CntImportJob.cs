using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CntImportJob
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

    public Guid SourceId { get; set; }

    public bool IgnoreHeader { get; set; }

    public string SharingInfoXml { get; set; } = null!;

    public Guid ReferrerId { get; set; }

    public Guid OwnerId { get; set; }

    public string SegmentIds { get; set; } = null!;

    public short LeadStatus { get; set; }

    public short VisibilityType { get; set; }

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual ICollection<CntImportJobDatum> CntImportJobData { get; set; } = new List<CntImportJobDatum>();
}
