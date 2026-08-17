using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public class SupplierGroup
{
    public long SupplierGroupId { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public long CompanyId { get; set; }
    public DateTime DateOfEntry { get; set; }
    public long EntryBy { get; set; }
}
