using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BizDomainInformation
{
    public Guid Id { get; set; }

    public string? CeophoneNumber { get; set; }

    public string? BusinessType { get; set; }

    public int? TotalEmployees { get; set; }

    public string? WebsiteAddress { get; set; }

    public string? City { get; set; }

    public string? MaxAdvertisingCost1 { get; set; }

    public string? MaxAdvertisingCost2 { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime ModifiedOn { get; set; }

    public Guid UserId { get; set; }

    public Guid BizDomainId { get; set; }
}
