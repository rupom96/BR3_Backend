using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;


namespace Repository.Repositories
{
	public class ControlAccount_Repo<T> : GenericRepository<ControlAccount>, IControlAccount_Repo<T>
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<ControlAccount> AppRead_WriteDbConn;


        public ControlAccount_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<ControlAccount>(context);
        }

        public IEnumerable<T?> ControlAccount(T? Entty)
        {

            string query = @"select ControlAccountId,Name from ControlAccount where ControlAccountId=@ControlAccountId ORDER BY Name; ";

            return (IEnumerable<T?>)AppRead_WriteDbConn.Query(query, Entty!);
        }

    }
}
