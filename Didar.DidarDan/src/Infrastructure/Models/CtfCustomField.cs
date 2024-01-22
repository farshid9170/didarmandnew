using System;
using System.Collections.Generic;

namespace Melad.CleanArchitecture.Infrastructure.Models;

public partial class CtfCustomField
{
    public Guid Id { get; set; }

    public string Key { get; set; } = null!;

    public Guid BizDomainId { get; set; }

    public short Type { get; set; }

    public int ControlType { get; set; }

    public int Order { get; set; }

    public bool IsSearchable { get; set; }

    public bool IsDeleted { get; set; }

    public string Title { get; set; } = null!;

    public string DefaultValue { get; set; } = null!;

    public bool IsRequired { get; set; }

    public string Options { get; set; } = null!;

    public bool ShowInAddContact { get; set; }

    public string ViewOptions { get; set; } = null!;

    public virtual AccBizDomain BizDomain { get; set; } = null!;

    public virtual ICollection<CtfCustomFieldValue> CtfCustomFieldValues { get; set; } = new List<CtfCustomFieldValue>();
}
