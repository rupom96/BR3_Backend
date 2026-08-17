using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{

    [Table("BiznessEventNoTag")]
    public partial class BiznessEventNoTag
    {
        [Key]
        public long BiznessEventNoTagId { get; set; }

        [StringLength(100)]
        public string? TagShortName { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string TagDescriptoin { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }

        public long EntryBy { get; set; }
    }
}