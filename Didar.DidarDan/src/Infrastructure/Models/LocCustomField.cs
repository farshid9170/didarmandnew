using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LocCustomField
{
    public Guid Id { get; set; }

    public string Key { get; set; } = null!;

    public int ValueType { get; set; }

    public string Properties { get; set; } = null!;

    public Guid CategoryId { get; set; }

    public virtual ICollection<LocCustomFieldValue> LocCustomFieldValues { get; set; } = new List<LocCustomFieldValue>();
}
