using DAL.Models;
using DAL.VMModel;

namespace Repository.Interfaces
{
    public interface IAccount_Repo
    {
        public IEnumerable<Account?> Account_List<T>(T? Entty);
        public IEnumerable<Account?> Account_Head<T>(T? Entty);
        public IEnumerable<Account?> HeadByIdentificationType<T>(T? Entty);
        public IList<Account> HeadByBankCashBothType<T>(T? Entty);

        public IList<Account> HeadWithoutBankCash<T>(T? Entty);
        //public IEnumerable<Account?> Account_HeadsOfSomeVouchers<T>(T? Entty);
        public IEnumerable<Account?> Account_HeadsOfSomeVouchers(VoucherVMMToFetchHeads? Entty);




    }
}
