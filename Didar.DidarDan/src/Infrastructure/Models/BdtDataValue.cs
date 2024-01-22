using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class BdtDataValue
{
    public Guid Id { get; set; }

    public Guid DataTypeId { get; set; }

    public Guid? ParentId { get; set; }

    public string UserData { get; set; } = null!;

    public short Index { get; set; }

    public int Code { get; set; }

    public virtual ICollection<BdtLocalizedDataValue> BdtLocalizedDataValues { get; set; } = new List<BdtLocalizedDataValue>();

    public virtual BdtDataType DataType { get; set; } = null!;
}
