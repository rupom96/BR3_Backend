using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FixedAccountsId")]
public partial class FixedAccountsId
{
    [Key]
    [Column("FixedAccountsId")]
    public long FixedAccountsId1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string TableName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("FixedAccountsIds")]
    public virtual Company Company { get; set; } = null!;
}
