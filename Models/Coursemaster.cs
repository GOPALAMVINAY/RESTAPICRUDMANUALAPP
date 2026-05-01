using System;
using System.Collections.Generic;

namespace RESTAPICRUDMANUALAPP.Models;

public partial class Coursemaster
{
    public int Id { get; set; }

    public string Coursename { get; set; } = null!;

    public int Duration { get; set; }

    public string Modules { get; set; } = null!;
}
