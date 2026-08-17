using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("COM_TemplateMain")]
public partial class ComTemplateMain
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [Column("title")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Title { get; set; }

    [Column("body")]
    [StringLength(2000)]
    [Unicode(false)]
    public string? Body { get; set; }
}
