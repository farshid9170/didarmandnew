using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class SmsReceiver
{
    public long Id { get; set; }

    public string MobileNumber { get; set; } = null!;

    public long SmsQueueId { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public long? PersonDidarId { get; set; }
}
