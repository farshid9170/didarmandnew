using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CtfCustomFieldValue
{
    public Guid ObjectId { get; set; }

    public Guid CustomFieldId { get; set; }

    public string Value { get; set; } = null!;

    public long? IntValue { get; set; }

    public Guid BizDomainId { get; set; }

    public Guid Id { get; set; }

    public virtual CtfCustomField CustomField { get; set; } = null!;
}
