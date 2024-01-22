using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmNoteTag
{
    public Guid Id { get; set; }

    public Guid NoteId { get; set; }

    public Guid TagId { get; set; }

    public DateTime RegisterTime { get; set; }

    public Guid OldTagId { get; set; }
}
