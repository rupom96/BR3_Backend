using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface ICashBankIdentification_Repo
    {
        public CashAndBankIdentification? GetByIdentificationType<T>(T? Entty);
        //public IEnumerable<T?> GetByIdentificationType(T? Entty);
        //public IList<CashAndBankIdentification?> GetCashBankRows();
        public IList<CashAndBankIdentification?> GetCashBankRows(CashAndBankIdentification? Entity);



    }
}
