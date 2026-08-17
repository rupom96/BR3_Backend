using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{

    public class BankExpense_Repo : GenericRepository<BankExpense>, IBankExpense_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<BankExpense> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<Bank> AppRead_WriteDbConnBank;



        public BankExpense_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<BankExpense>(_context);
            AppRead_WriteDbConnBank = new AppRead_WriteDbConn<Bank>(_context);

        }

        public BankExpense? Get_BankExpenseInfoByBankId(BankExpense? Entty)
        {
            string query = @"SELECT TOP(1) BankExpenseId, BankId, CreditCardChargeP, POSMachineChargeP, CashBackAmount, CompanyId FROM BankExpense where CompanyId=@CompanyId and BankId=@BankId";
            return (BankExpense?)AppRead_WriteDbConn.QuerySingle(query, Entty!);
        }
        public IList<Bank?> Get_AllBanksFromBankExpense(BankExpense? Entty)
        {
            string query = @"select BankExpense.BankId,REPLACE(REPLACE(REPLACE(Bank.BankName, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') as BankName from BankExpense left join Bank on BankExpense.BankId=Bank.BankId where BankExpense.CompanyId=@CompanyId";
            return (IList<Bank?>)AppRead_WriteDbConnBank.Query(query, Entty!);
        }



        //post

        public int? Update_BankExpenseByBankId(BankExpense? Entty)
        {
            string query = @"UPDATE BankExpense
                            SET POSMachineChargeP=@POSMachineChargeP, CashBackAmount=@CashBackAmount
                            WHERE	CompanyId=@CompanyId and BankId=@BankId";
            return AppRead_WriteDbConn.Execute(query, Entty!);
        }

    }

}
