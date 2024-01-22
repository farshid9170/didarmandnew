using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class OcaGroup
{
    public Guid Id { get; set; }

    public int? SendingPolicy { get; set; }

    public Guid? CommonDataRootId1 { get; set; }

    public Guid? CommonDataRootId2 { get; set; }

    public string? ContactNumberPattern { get; set; }

    public int? StartValueOfIdentityNumber { get; set; }

    public Guid? CommonDataRootId3 { get; set; }

    public Guid? CommonDataRootId4 { get; set; }

    public string DefaultEmail { get; set; } = null!;

    public virtual ICollection<OcaGroupMembership> OcaGroupMemberships { get; set; } = new List<OcaGroupMembership>();

    public virtual ICollection<OcaLocalizedGroup> OcaLocalizedGroups { get; set; } = new List<OcaLocalizedGroup>();
}
