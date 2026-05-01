using System;
using System.Collections.Generic;

namespace RESTAPICRUDMANUALAPP.Models;

public partial class Employee
{
    public int Employeeid { get; set; }

    public string? Empname { get; set; }

    public string? Empdept { get; set; }

    public int? Empsalary { get; set; }
}
