using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class OcaActivity
{
    public Guid Id { get; set; }

    public Guid SenderId { get; set; }

    public Guid ReceiverId { get; set; }

    public Guid ContactId { get; set; }

    public bool IsRead { get; set; }

    public bool IsAccepted { get; set; }

    public bool IsDeleted { get; set; }

    public int ReferType { get; set; }

    public int Priority { get; set; }

    public int Status { get; set; }

    public string InitialTitle { get; set; } = null!;

    public string InitialBody { get; set; } = null!;

    public int CompletePercentage { get; set; }

    public DateTime SendDateTime { get; set; }

    public DateTime CompletedDateTime { get; set; }

    public DateTime DueDateTime { get; set; }

    public string? SenderFullName { get; set; }

    public byte? EventFlag { get; set; }

    public DateTime? LastUpdateDateTime { get; set; }
}
