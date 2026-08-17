using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class CashAndBankIdentification
    {
        public long IdentificationId { get; set; }
        public string? IdentificationType { get; set; }
        public long? ControlAccountId { get; set; }
        public long? SubsidiaryAccountId { get; set; }
        public long CompanyId { get; set; }
    }
}
