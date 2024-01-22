using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LocCustomFieldValue
{
    public Guid ObjectId { get; set; }

    public Guid CustomFieldId { get; set; }

    public Guid TypeId { get; set; }

    public string StrValue { get; set; } = null!;

    public int IntValue { get; set; }

    public double FloatValue { get; set; }

    public bool BitValue { get; set; }

    public DateTime TimeValue { get; set; }

    public virtual LocCustomField CustomField { get; set; } = null!;
}
