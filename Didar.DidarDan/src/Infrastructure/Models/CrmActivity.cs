using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmActivity
{
    public Guid Id { get; set; }

    public Guid BizdomainId { get; set; }

    public string Title { get; set; } = null!;

    public string Note { get; set; } = null!;

    public string ResultNote { get; set; } = null!;

    public Guid ActivityTypeId { get; set; }

    public bool IsPrivate { get; set; }

    public bool IsDone { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsPinned { get; set; }

    public bool IsKeepInTouch { get; set; }

    public byte DueDateType { get; set; }

    public DateTime OriginalDueDate { get; set; }

    public DateTime DueDate { get; set; }

    public DateTime DoneDate { get; set; }

    public DateTime RegisterDate { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public DateTime LastPokeDate { get; set; }

    public int Duration { get; set; }

    public Guid DealId { get; set; }

    public Guid CaseId { get; set; }

    public Guid TicketId { get; set; }

    public Guid ActivityGroupId { get; set; }

    public byte RecurrenceType { get; set; }

    public int RecurrenceData { get; set; }

    public DateTime RecurrenceEndDate { get; set; }

    public Guid CreatorId { get; set; }

    public Guid OwnerId { get; set; }

    public DateTime? FinishDate { get; set; }

    public byte FeedbackType { get; set; }

    public bool? IsOverdue { get; set; }

    public Guid UpdaterId { get; set; }

    public DateTime? NextOccurrence { get; set; }

    public bool? HasResultNote { get; set; }

    public byte[] Rv { get; set; } = null!;

    public bool IsSystem { get; set; }

    public Guid TicketBizdomainId { get; set; }

    public int SourceTypeId { get; set; }

    public virtual CrmSourceType SourceType { get; set; } = null!;
}
