using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmDiscount
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string DiscountCode { get; set; } = null!;

    public short DiscountType { get; set; }

    public short DiscountUsageType { get; set; }

    public long Amount { get; set; }

    public int MaxUsage { get; set; }

    public int UsedCount { get; set; }

    public string Statistics { get; set; } = null!;

    public string ViewOptions { get; set; } = null!;

    public DateTime ExpirationDate { get; set; }

    public DateTime RegisterTime { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public short DiscountModelType { get; set; }

    public short FreeDays { get; set; }

    public short UsagePerBizdomain { get; set; }

    public string AffiliatorCode { get; set; } = null!;

    public string UtmChannel { get; set; } = null!;

    public string UtmSource { get; set; } = null!;

    public string UtmMedium { get; set; } = null!;

    public string UtmCampaign { get; set; } = null!;

    public int? PackageCode { get; set; }
}
