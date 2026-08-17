using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public class AccountsAnalysisHeadAssign
{
    public long AccountAnalysisAssignId { get; set; }
    public long AnalysisHeadId { get; set; }
    public long AccountsId { get; set; }
    public string? AnalysisLayer { get; set; }
    public long EntryBy { get; set; }
    public DateTime DateOfEntry { get; set; }
}
