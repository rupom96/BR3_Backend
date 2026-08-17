using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("COM_Template_Tags")]
public partial class ComTemplateTag
{
    [Key]
    public long Id { get; set; }

    [Column("title")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Title { get; set; }

    [Column("tag")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Tag { get; set; }

    [Column("description")]
    [StringLength(200)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column("thealias")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Thealias { get; set; }
}
