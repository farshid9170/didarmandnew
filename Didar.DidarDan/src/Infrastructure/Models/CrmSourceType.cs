using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CrmSourceType
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<CntContact> CntContacts { get; set; } = new List<CntContact>();

    public virtual ICollection<CrmActivity> CrmActivities { get; set; } = new List<CrmActivity>();

    public virtual ICollection<CrmCase> CrmCases { get; set; } = new List<CrmCase>();

    public virtual ICollection<CrmDeal> CrmDeals { get; set; } = new List<CrmDeal>();
}
