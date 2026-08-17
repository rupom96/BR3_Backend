using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class PaymentModeSetup_VM
    {
        public virtual string? PaymentModeName { get; set; }
        public virtual long? SubPaymentModeId { get; set; }
        public virtual string? SubPaymentModeName { get; set; }
        public virtual long? BankId { get; set; }
        public virtual double? CreditCardChargeP { get; set; }

        public virtual string? BankName { get; set; }
        
        public virtual double? POSMachineChargeP { get; set; }
        public virtual double? CashBackAmount { get; set; }
        public virtual long? CompanyId { get; set; }

        public virtual IList<CardEMIDeduction>? BankEMIDetails { get; set; }
        public virtual SecurityUser? userInfo { get; set; }

    }
}
