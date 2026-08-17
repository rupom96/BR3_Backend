using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempCQDCollection")]
public partial class TempCqdcollection
{
    public long? CustomerId { get; set; }

    [Unicode(false)]
    public string? CusName { get; set; }

    public long? LocationId { get; set; }

    [Unicode(false)]
    public string? LocName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ChequeDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CollDate { get; set; }

    [Unicode(false)]
    public string? ChequeNo { get; set; }

    public long? BankId { get; set; }

    [Unicode(false)]
    public string? BankName { get; set; }

    public double? ChequeAmount { get; set; }

    public double? CollAmount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserName { get; set; }

    public long? UserId { get; set; }

    [Key]
    public long RowId { get; set; }
}
