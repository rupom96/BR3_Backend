using DAL.DBContext;
using DAL.Models;
using Repository.Interfaces;
using Service.IServices;

namespace Service.Services
{
    using Repository.Repositories;

    public class Company_Svr : ICompany_Svr
    {
        private readonly DB_Context _context;
        public ICompany _Company_Repo { get; private set; }
        public Company_Svr(DB_Context context)
        {
            _context = context;
            _Company_Repo = new Company_Repo(context);
        }

        public IEnumerable<T> Company1_<T>(T? Entty)
        {
            Company Company = new();
            return (IEnumerable<T>)_Company_Repo.Company_List1<T>(Entty);
        }

        //public async Task<IEnumerable<T?>> Company_<T>(T? Entty)
        //{
        //    Company Company = new();
        //    return (IEnumerable<T?>)await _Company_Repo.Company_List<T?>(Entty);
        //}

        public IEnumerable<T?> Company_<T>(T? Entty)
        {
            return (IEnumerable<T?>)_Company_Repo.Company_List<T?>(Entty).AsEnumerable();

        }

    }

}
