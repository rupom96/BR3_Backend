
using DAL.Models;
using Microsoft.AspNetCore.Mvc;


namespace DAL.VMModel
{
    public class AccountsAnalysisHeadAssignMOD
    {
        public long? AccountAnalysisAssignId { get; set; }
        public long? AnalysisHeadId { get; set; }
        public long? AccountsId { get; set; }

        public long? AnalysisGroupId { get; set; }

        public long? CompanyId { get; set; }
        public long? LocationId { get; set; }

    }
}