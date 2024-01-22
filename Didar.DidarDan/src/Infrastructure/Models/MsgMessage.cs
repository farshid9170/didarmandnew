using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class MsgMessage
{
    public Guid MessageId { get; set; }

    public Guid MessageDataId { get; set; }

    public int FolderId { get; set; }

    public string ReceiverData { get; set; } = null!;

    public byte SendingMethod { get; set; }

    public DateTime SendDate { get; set; }

    public long RetryPeriod { get; set; }

    public DateTime ExpireOrDeliverDate { get; set; }

    public byte Status { get; set; }

    public Guid OwnerId { get; set; }

    public bool IsRead { get; set; }

    public virtual MsgMessageDatum MessageData { get; set; } = null!;

    public virtual ICollection<MsgLabel> Labels { get; set; } = new List<MsgLabel>();
}
