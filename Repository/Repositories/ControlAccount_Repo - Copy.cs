using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;
using System.Collections;


namespace Repository.Repositories
{
    public class ControlAccount_Repo : GenericRepository<ControlAccount>, IControlAccount_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<ControlAccount> AppRead_WriteDbConn;


        public ControlAccount_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<ControlAccount>(context);
        }

        public IEnumerable<T?> ControlAccount<T>(ControlAccount? Entty)
        {
            T newCircle = new T();

            ControlAccount obj = new(Entty);

            string query = @"select ControlAccountId,Name from ControlAccount where ControlAccountId='" + Entty!.ControlAccountId + "' ; ";


            return (IEnumerable<T?>)AppRead_WriteDbConn.Query(query);
        }

    }
}
