using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public class Department
{
    public long DepartmentId { get; set; }
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public long CompanyId { get; set; }
    public DateTime DateOfEntry { get; set; }
    public long? EntryBy { get; set; }
}
