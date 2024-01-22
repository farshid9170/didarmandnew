using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class ItmGiftItem
{
    public Guid ItemId { get; set; }

    public bool Birthday { get; set; }

    public bool Valentine { get; set; }

    public bool NewYear { get; set; }

    public bool Anniversary { get; set; }

    public bool Religious { get; set; }

    public bool Wedding { get; set; }

    public bool CareerOrAcademic { get; set; }

    public bool FatherDay { get; set; }

    public bool MotherDay { get; set; }

    public bool OtherEvents { get; set; }

    public bool Girl { get; set; }

    public bool Boy { get; set; }

    public bool Men { get; set; }

    public bool Women { get; set; }

    public bool Child { get; set; }

    public bool Baby { get; set; }
}
