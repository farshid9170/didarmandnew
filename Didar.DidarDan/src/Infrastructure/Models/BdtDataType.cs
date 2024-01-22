using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BdtDataType
{
    public Guid Id { get; set; }

    public string Key { get; set; } = null!;

    public short MaxLevel { get; set; }

    public virtual ICollection<BdtDataValue> BdtDataValues { get; set; } = new List<BdtDataValue>();

    public virtual ICollection<BdtLocalizedDataType> BdtLocalizedDataTypes { get; set; } = new List<BdtLocalizedDataType>();
}
