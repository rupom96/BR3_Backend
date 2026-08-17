using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("tempCreditRealizationMatrix_Right")]
public partial class TempCreditRealizationMatrixRight
{
    [Key]
    public long Id { get; set; }

    public long? LeftId { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string IdNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public double Amount { get; set; }

    public bool IsDone { get; set; }

    public long BuyerId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("TempCreditRealizationMatrixRights")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("LeftId")]
    [InverseProperty("TempCreditRealizationMatrixRights")]
    public virtual TempCreditRealizationMatrixLeft? Left { get; set; }
}
