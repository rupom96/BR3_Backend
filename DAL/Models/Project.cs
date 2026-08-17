using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    [Table("Project")]
    public partial class Project
    {
        [Key]
        public long ProjectId { get; set; }

        [StringLength(40)]
        [Unicode(false)]
        public string? Code { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? Name { get; set; } = null!;

        [StringLength(250)]
        [Unicode(false)]
        public string? Description { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime StartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime EndDate { get; set; }

        public long? EnteredBy { get; set; }

        public long? CompanyId { get; set; }

        public long? ProjectGroupId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }

        public double? ContractValue { get; set; }

        public long? BuyerId { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? BuyerAccountManager { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? Phone { get; set; }

        [Column("NOAAcceptanceLetterSubmissionDate", TypeName = "datetime")]
        public DateTime? NoaacceptanceLetterSubmissionDate { get; set; }

        public double? PerformanceSecurityAmount { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ValidityOfPerformanceSecurityDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? LastDateOfPerformanceSecuritySubmission { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ContractSigningDate { get; set; }

        [StringLength(1)]
        [Unicode(false)]
        public string? Priority { get; set; }

        public long? DefaultLocationId { get; set; }


    }
}