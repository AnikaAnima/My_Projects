using System;
using System.Collections.Generic;

namespace FE55332Api.Data.Entities;

public partial class Property
{
    public int Code { get; set; }

    public string EstateName { get; set; } = null!;

    public string LocationAddress { get; set; } = null!;

    public string LeaseContract { get; set; } = null!;
}
