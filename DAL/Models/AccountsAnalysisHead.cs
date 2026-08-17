using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public class AccountsAnalysisHead
{
    public long AnalysisHeadId { get; set; }
    public long AnalysisGroupId { get; set; }
    public string? Code { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
    public long CompanyId { get; set; }
    public long LocationId { get; set; }
    public long EntryBy { get; set; }
    public DateTime DateOfEntry { get; set; }
}
