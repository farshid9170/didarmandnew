using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmImportPricingInfo
{
    public Guid Id { get; set; }

    public int ActiveDealCount { get; set; }

    public int RemainingActiveDealCount { get; set; }

    public int CompanyCount { get; set; }

    public int RemainingCompanyCount { get; set; }

    public int PersonCount { get; set; }

    public int RemainingPersonCount { get; set; }

    public bool ProductEnabled { get; set; }

    public bool LostReasonEnabled { get; set; }

    public bool SourceEnabled { get; set; }

    public bool CaseEnableds { get; set; }

    public bool LabelEnabled { get; set; }

    public bool VisibilityEnabled { get; set; }

    public bool SegmentEnabled { get; set; }

    public bool ImportStarted { get; set; }

    public int PipeLineCount { get; set; }

    public int RemainingPipelineCount { get; set; }

    public virtual CrmImport IdNavigation { get; set; } = null!;
}
