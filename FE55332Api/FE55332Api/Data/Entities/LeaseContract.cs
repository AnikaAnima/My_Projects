using System;
using System.Collections.Generic;

namespace FE55332Api.Data.Entities;

public partial class LeaseContract
{
    public int Number { get; set; }

    public DateTime CommencementDate { get; set; }

    public double MonthlyRentAmount { get; set; }

    public string CurrentContractStatus { get; set; } = null!;

    public int PropertyCode { get; set; }
}
