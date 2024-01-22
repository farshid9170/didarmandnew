using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class Prmproperty
{
    public Guid Id { get; set; }

    public string ControlType { get; set; } = null!;

    public bool IsMandatory { get; set; }

    public bool IsEditable { get; set; }

    public bool ShowInSignUpForm { get; set; }

    public virtual ICollection<PrmlocalizeProperty> PrmlocalizeProperties { get; set; } = new List<PrmlocalizeProperty>();
}
