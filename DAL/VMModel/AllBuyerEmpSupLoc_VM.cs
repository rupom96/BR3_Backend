
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace DAL.VMModel
{
    public class AllBuyerEmpSupLoc_VM
    {
        public string? Name { get; set; }
        public int? Id { get; set; }
        public string? TableName { get; set; }
        public int? CompanyId { get; set; }
    }
}

