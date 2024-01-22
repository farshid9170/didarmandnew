using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class MsgLabel
{
    public Guid LabelId { get; set; }

    public string Name { get; set; } = null!;

    public Guid OwnerId { get; set; }

    public virtual ICollection<MsgMessage> Messages { get; set; } = new List<MsgMessage>();
}
