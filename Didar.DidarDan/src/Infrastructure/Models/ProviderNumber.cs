using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ProviderNumber
{
    public long Id { get; set; }

    public Guid BizDomainId { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int ProviderCode { get; set; }

    public string ProviderName { get; set; } = null!;
}
