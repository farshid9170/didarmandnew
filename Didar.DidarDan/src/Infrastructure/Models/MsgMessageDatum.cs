using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class MsgMessageDatum
{
    public Guid MessageDataId { get; set; }

    public string Subject { get; set; } = null!;

    public string Body { get; set; } = null!;

    public string From { get; set; } = null!;

    public string To { get; set; } = null!;

    public string Cc { get; set; } = null!;

    public virtual ICollection<MsgMessage> MsgMessages { get; set; } = new List<MsgMessage>();
}
