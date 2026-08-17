using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AllCompany")]
public partial class AllCompany
{
    [Key]
    public long AllCompanyId { get; set; }

    /// <summary>
    /// Importer=IMP,CNF=CNF,Freight=FRT,PSI=PSI,Agent=AGT,Insurance=INS,Carrier=CRR
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ContactPerson { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string Address1 { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? Address2 { get; set; }

    public long CountryId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Fax { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string CellPhone { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    public long? SisterConcern { get; set; }

    [InverseProperty("Reference")]
    public virtual ICollection<Adjustment> Adjustments { get; } = new List<Adjustment>();

    [ForeignKey("CompanyId")]
    [InverseProperty("AllCompanyCompanies")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Cnfagent")]
    public virtual ICollection<CostSheetCnf> CostSheetCnfs { get; } = new List<CostSheetCnf>();

    [InverseProperty("FreightCompany")]
    public virtual ICollection<CostSheetFreight> CostSheetFreights { get; } = new List<CostSheetFreight>();

    [InverseProperty("InsuranceComapny")]
    public virtual ICollection<CostSheetIn> CostSheetIns { get; } = new List<CostSheetIn>();

    [InverseProperty("Psicompany")]
    public virtual ICollection<CostSheetPsisg> CostSheetPsisgs { get; } = new List<CostSheetPsisg>();

    [InverseProperty("Importer")]
    public virtual ICollection<CostSheet> CostSheets { get; } = new List<CostSheet>();

    [ForeignKey("CountryId")]
    [InverseProperty("AllCompanies")]
    public virtual Country Country { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("AllCompanies")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("Agent")]
    public virtual ICollection<LpurchaseInAdditional> LpurchaseInAdditionalAgents { get; } = new List<LpurchaseInAdditional>();

    [InverseProperty("Importer")]
    public virtual ICollection<LpurchaseInAdditional> LpurchaseInAdditionalImporters { get; } = new List<LpurchaseInAdditional>();

    [InverseProperty("Currier")]
    public virtual ICollection<ReplacementOut> ReplacementOuts { get; } = new List<ReplacementOut>();

    [InverseProperty("Carrier")]
    public virtual ICollection<SalesOrderDelivery> SalesOrderDeliveries { get; } = new List<SalesOrderDelivery>();

    [ForeignKey("SisterConcern")]
    [InverseProperty("AllCompanySisterConcernNavigations")]
    public virtual Company? SisterConcernNavigation { get; set; }

    [InverseProperty("Transformation")]
    public virtual ICollection<VehicleMovement> VehicleMovements { get; } = new List<VehicleMovement>();
}
