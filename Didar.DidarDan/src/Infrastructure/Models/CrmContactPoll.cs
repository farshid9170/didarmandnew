using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmContactPoll
{
    public Guid Id { get; set; }

    public Guid? PollId { get; set; }

    public Guid ContactId { get; set; }

    public DateTime RegisterTime { get; set; }

    public virtual CntContact Contact { get; set; } = null!;

    public virtual ICollection<CrmContactPollAnswer> CrmContactPollAnswers { get; set; } = new List<CrmContactPollAnswer>();
}
