using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{

    public class CardEMIDeduction_Repo : GenericRepository<CardEMIDeduction>, ICardEMIDeduction_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<CardEMIDeduction> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<PaymentModeSetup_VM> AppRead_WriteDbConnPaymentModeSetupVM;



        public CardEMIDeduction_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<CardEMIDeduction>(_context);
            //AppRead_WriteDbConnPaymentModeSetupVM = new AppRead_WriteDbConn<PaymentModeSetup_VM>(_context);
        }


        // GET
        public IList<CardEMIDeduction> GetCardEMIDeductionByBankId(CardEMIDeduction? Entty)
        {
            string query = @"SELECT CardEMIDeductionId, REPLACE(REPLACE(REPLACE(Name, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') as Name,NoOfInstallment,DeductionRate FROM CardEMIDeduction where EMIBankId=@EMIBankId ORDER BY NoOfInstallment ASC;";
            return (IList<CardEMIDeduction>)AppRead_WriteDbConn.Query(query, Entty!);
        }



        //POST
        //public int? Update_PaymentModeBankIdWithNoPID(PaymentModeSetup_VM? obj)
        //{
        //    string query = @"UPDATE PaymentMode
        //                        SET BankId = @BankId
        //                        FROM     PaymentMode LEFT JOIN
        //                                          BankExpense ON PaymentMode.BankId = BankExpense.BankId LEFT JOIN
        //                                          Bank ON BankExpense.BankId = Bank.BankId LEFT JOIN
        //                                          PaymentMode AS PaymentMode_1 ON PaymentMode.ParentId = PaymentMode_1.PaymentModeId 
        //                        WHERE			  PaymentMode.Name = @PaymentModeName
        //                        AND PaymentMode.CompanyId = @CompanyId and (PaymentMode.ParentId IS NULL OR PaymentMode.ParentId=0)";
        //    return AppRead_WriteDbConn.Execute(query, obj!);
        //}
        //public int? Update_PaymentModeBankIdWithPID(PaymentModeSetup_VM? obj)
        //{
        //    string query = @"UPDATE PaymentMode
        //                    SET BankId = @BankId
        //                    FROM     PaymentMode LEFT JOIN
        //                                      BankExpense ON PaymentMode.BankId = BankExpense.BankId LEFT JOIN
        //                                      Bank ON BankExpense.BankId = Bank.BankId LEFT JOIN
        //                                      PaymentMode AS PaymentMode_1 ON PaymentMode.ParentId = PaymentMode_1.PaymentModeId
        //                    WHERE			  PaymentMode_1.Name= @PaymentModeName AND PaymentMode.Name=@SubPaymentModeName
        //                    AND PaymentMode.CompanyId = @CompanyId and (PaymentMode.ParentId IS NOT NULL OR PaymentMode.ParentId<>0);";
        //    return AppRead_WriteDbConn.Execute(query, obj!);
        //}

        public int? Update_CardEMIDeductionById(CardEMIDeduction? obj)
        {
            string query = @"UPDATE CardEMIDeduction
                            SET Name = @Name, NoOfInstallment=@NoOfInstallment, DeductionRate=@DeductionRate
                            WHERE	   CardEMIDeductionId=@CardEMIDeductionId;";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }

        public int? Delete_CardEMIDeductionById(CardEMIDeduction? obj)
        {
            //@"Delete From VoucherDetail WHERE  (VoucherDetailId = @VoucherDetailId)";
            string query = @"Delete From CardEMIDeduction
                            WHERE	CardEMIDeductionId=@CardEMIDeductionId;";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }

        public int? Insert_CardEMIDeduction(CardEMIDeduction? obj)
        {
            string query = @"INSERT INTO CardEMIDeduction (Name, NoOfInstallment, DeductionRate, DateOfEntry, EMIBankId)
                            VALUES (@Name, @NoOfInstallment, @DeductionRate, @DateOfEntry, @EMIBankId);";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }

    }
}
