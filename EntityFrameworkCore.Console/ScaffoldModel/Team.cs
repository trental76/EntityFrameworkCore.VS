using System;
using System.Collections.Generic;

namespace EntityFrameworkCore.Console.ScaffoldModel;

public partial class Team
{
    public int Id { get; set; }

    public int TeamId { get; set; }

    public string? Name { get; set; }

    public string CreatedDate { get; set; } = null!;
}
