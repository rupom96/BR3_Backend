using DAL.Models;
using DAL.VMModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IPaymentMode_Repo
    {
        public IList<PaymentMode?> GetPaymentModeByLocationId(PaymentMode? Entty);
        public IList<PaymentMode?> GetSubPaymentModeByLocationId(PaymentMode? Entty);
        public IList<PaymentModeSetup_VM?> GetPaymentModeSetupGridDataAll(PaymentMode? Entty);
        public int? Update_PaymentModeBankIdWithNoPID(PaymentModeSetup_VM? obj);
        public int? Update_PaymentModeBankIdWithPID(PaymentModeSetup_VM? obj);

        public int? Delete_PaymentModeBankIdWithNoPID(PaymentModeSetup_VM? obj);
        public int? Delete_PaymentModeBankIdWithPID(PaymentModeSetup_VM? obj);

        public IList<PaymentMode?> GetPaymentModeOptsAllLocation(PaymentMode? Entty);
        public IList<PaymentModeSetup_VM?> GetSubPaymentModeOptsAllLocation(PaymentMode? Entty);

        public IList<PaymentMode?> GetPaymentModesAll(PaymentMode? Entty);
        public int? Insert_PaymentMode(PaymentMode? obj);
        public int? Insert_SubPaymentMode(PaymentMode? obj);
        public int? Update_PaymentMode(PaymentMode_VM? obj);
        public int? Update_SubPaymentMode(PaymentMode_VM? obj);

    }
}
