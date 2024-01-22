using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class OcaGroupMembership
{
    public Guid MemberId { get; set; }

    public Guid GroupId { get; set; }

    public string? PermitPriorities { get; set; }

    public string? PermitClassifications { get; set; }

    public string? AccessType { get; set; }

    public string? Responsibility { get; set; }

    public virtual OcaGroup Group { get; set; } = null!;
}
