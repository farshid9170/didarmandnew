using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class AccountingFieldMapping
{
    public long Id { get; set; }

    public long BizDomainProviderId { get; set; }

    public string ThirdPartyFieldName { get; set; } = null!;

    public string DidarFieldName { get; set; } = null!;

    public bool IsCustomField { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
