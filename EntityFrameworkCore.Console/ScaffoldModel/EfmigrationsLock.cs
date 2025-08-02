using System;
using System.Collections.Generic;

namespace EntityFrameworkCore.Console.ScaffoldModel;

public partial class EfmigrationsLock
{
    public int Id { get; set; }

    public string Timestamp { get; set; } = null!;
}
