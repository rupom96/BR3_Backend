using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    [Table("AccGroup")]
    [Index("Code", "Name", "LocationId", "CompanyId", Name = "Ind")]
    public partial class AccGroup
    {
        [Key]
        public int AccGroupId { get; set; }

        [StringLength(2)]
        [Unicode(false)]
        public string? Code { get; set; }

        [StringLength(25)]
        [Unicode(false)]
        public string Name { get; set; } = null!;

        [StringLength(6)]
        [Unicode(false)]
        public string BalanceType { get; set; } = null!;

        public long LocationId { get; set; }

        public long EnteredBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }

        public long CompanyId { get; set; }

        //[InverseProperty("AccGroup")]
        //public virtual ICollection<AccSubGroup> AccSubGroups { get; } = new List<AccSubGroup>();

        //[InverseProperty("AccGroup")]
        //public virtual ICollection<Account> Accounts { get; } = new List<Account>();

        //[ForeignKey("CompanyId")]
        //[InverseProperty("AccGroups")]
        //public virtual Company Company { get; set; } = null!;

        //[InverseProperty("AccGroup")]
        //public virtual ICollection<ControlAccount> ControlAccounts { get; } = new List<ControlAccount>();

        //[ForeignKey("EnteredBy")]
        //[InverseProperty("AccGroups")]
        //public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

        //[ForeignKey("LocationId")]
        //[InverseProperty("AccGroups")]
        //public virtual Location Location { get; set; } = null!;

        //[InverseProperty("AccGroup")]
        //public virtual ICollection<SubsidiaryAccount> SubsidiaryAccounts { get; } = new List<SubsidiaryAccount>();
    }
}