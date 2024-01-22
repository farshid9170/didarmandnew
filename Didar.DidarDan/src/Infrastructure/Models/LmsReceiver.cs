using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class LmsReceiver
{
    public long Id { get; set; }

    public Guid MessageId { get; set; }

    public string Receiver { get; set; } = null!;

    public DateTime SendDate { get; set; }

    public DateTime ActualSendDate { get; set; }

    public DateTime DeliveryDate { get; set; }

    public int TryCount { get; set; }

    public int SendingStatus { get; set; }

    public long TrackingCode { get; set; }

    public long? PersonId { get; set; }

    public virtual ICollection<LmsLog> LmsLogs { get; set; } = new List<LmsLog>();

    public virtual LmsMessage Message { get; set; } = null!;
}
