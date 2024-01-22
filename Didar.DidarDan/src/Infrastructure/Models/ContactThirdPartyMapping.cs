using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ContactThirdPartyMapping
{
    public long Id { get; set; }

    public long DidarId { get; set; }

    public string ThirdPartyContactCode { get; set; } = null!;

    public long BizDomainProviderId { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
