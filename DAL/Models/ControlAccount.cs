using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    [Table("ControlAccount")]
    [Index("CompanyId", "LocationId", Name = "NonClusteredIndex-20150505-171348")]
    public partial class ControlAccount
    {
        [Key]
        public long ControlAccountId { get; set; }

        [StringLength(30)]
        [Unicode(false)]
        public string? Code { get; set; }

        [StringLength(50)]
        public string Name { get; set; } = null!;

        public int AccGroupId { get; set; }

        public long AccSubGroupId { get; set; }

        public long CompanyId { get; set; }

        public long LocationId { get; set; }

        public long EnteredBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }

    }
}