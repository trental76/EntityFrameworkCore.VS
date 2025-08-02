using System;
using System.Collections.Generic;

namespace EntityFrameworkCore.Console.ScaffoldModel;

public partial class Coach
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string CreatedDate { get; set; } = null!;
}
