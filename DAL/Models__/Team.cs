using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Team")]
public partial class Team
{
    [Key]
    public long TeamId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TeamName { get; set; }

    public long? TeamLeaderId { get; set; }

    [InverseProperty("Team")]
    public virtual ICollection<BuyerUnverified> BuyerUnverifieds { get; } = new List<BuyerUnverified>();

    [ForeignKey("TeamLeaderId")]
    [InverseProperty("Teams")]
    public virtual BuyerUnverified? TeamLeader { get; set; }
}
