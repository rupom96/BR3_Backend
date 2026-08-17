using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IBankExpense_Repo
    {
        public BankExpense? Get_BankExpenseInfoByBankId(BankExpense? Entty);
        public IList<Bank?> Get_AllBanksFromBankExpense(BankExpense? Entty);
        public int? Update_BankExpenseByBankId(BankExpense? Entty);

    }
}
