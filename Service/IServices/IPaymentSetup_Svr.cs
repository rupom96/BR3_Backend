using DAL.Models;
using DAL.VMModel;
using System.Collections.Generic;

namespace Service.IServices
{
    //IPaymentSetup
    public interface IPaymentSetup_Svr
    {
        //public BankExpense? Get_BankExpenseInfoByBankId(BankExpense? Entity);
        public PaymentModeSetup_VM? Get_BankExpenseInfoByBankId(BankExpense? Entity);
        public IList<Bank?> Get_BanksFromBank(Bank? Entity);


        public IList<CardEMIDeduction?> Get_CardEMIDeductionRowsByBankId(CardEMIDeduction? Entity);
        public IList<PaymentModeSetup_VM?> Get_PaymentModeGridData(PaymentMode? Entity);
        public IList<Bank?> Get_AllBanksFromBankExpense(BankExpense? Entity);


        //public int? Update_PaymentModeBankIds(IList<PaymentModeSetup_VM?> obj);
        public int? Update_PaymentModeBankIds(IList<PaymentModeSetup_VM>? Entity);
        public int? Delete_PaymentSubPaymentMode(PaymentModeSetup_VM? Entity);
        public int? Update_BankExpenseRows(IList<BankExpense> BankExpenseObj);
        public int? Save_CardEMIDeductionRows(IList<CardEMIDeduction> Entity);

        public IList<PaymentMode>? Get_PaymentModeOptsAllLocation(PaymentMode entity);
        public IList<PaymentModeSetup_VM>? Get_SubPaymentModeOptsAllLocation(PaymentMode entity);

        public int? Insert_PaymentModeName(PaymentModeSetup_VM obj);
        public int? Insert_SubPaymentModeName(PaymentModeSetup_VM obj);
        public int? Update_SubPaymentModeName(PaymentMode_VM obj);
        public int? Update_PaymentModeName(PaymentMode_VM obj);

    }
}
