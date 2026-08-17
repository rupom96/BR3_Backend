using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public class BuyerGroup
{
    public long BuyerGroupId { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool DistributionSales { get; set; }
    public bool RetailSales { get; set; }
    public bool Pos { get; set; }
    public bool Corporate { get; set; }
    public bool QuickSales { get; set; }
    public long CompanyId { get; set; }
    public DateTime DateOfEntry { get; set; }
    public long EntryBy { get; set; }
}
