using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmContactPollAnswer
{
    public Guid Id { get; set; }

    public Guid ContactPollId { get; set; }

    public int QuestionIndex { get; set; }

    public int AnswerIndex { get; set; }

    public Guid PollId { get; set; }

    public virtual CrmContactPoll ContactPoll { get; set; } = null!;
}
