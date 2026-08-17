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

    public class Bank_Repo : GenericRepository<Bank>, IBank_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<Bank> AppRead_WriteDbConn;

        public Bank_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Bank>(_context);
            //AppRead_WriteDbConnBank = new AppRead_WriteDbConn<Bank>(_context);

        }

        public IList<Bank?> Get_BanksFromBank(Bank? Entty)
        {
            string query = @"select Bank.BankId,REPLACE(REPLACE(REPLACE(Bank.BankName, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') as BankName from Bank where Bank.CompanyId=@CompanyId";
            return (IList<Bank?>)AppRead_WriteDbConn.Query(query, Entty!);
        }



        //post

        //public int? Update_BankByBankId(Bank? Entty)
        //{
        //    string query = @"UPDATE BankExpense
        //                    SET POSMachineChargeP=@POSMachineChargeP, CashBackAmount=@CashBackAmount
        //                    WHERE	CompanyId=@CompanyId and BankId=@BankId";
        //    return AppRead_WriteDbConn.Execute(query, Entty!);
        //}

    }

}
