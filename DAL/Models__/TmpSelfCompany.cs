using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("tmpSelfCompany")]
public partial class TmpSelfCompany
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    public long? ParentCompanyId { get; set; }

    public long? ChildCompanyId { get; set; }

    public long? BuyerId { get; set; }

    public long? AreaId { get; set; }

    public long? UserId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? UserName { get; set; }
}
