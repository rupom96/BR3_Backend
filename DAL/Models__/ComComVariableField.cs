using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Com_ComVariableField")]
public partial class ComComVariableField
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? EntityName { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? FieldName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? RealName { get; set; }

    [Column("tablename")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Tablename { get; set; }
}
