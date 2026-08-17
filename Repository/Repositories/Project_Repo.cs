using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Repository.Interfaces;


namespace Repository.Repositories
{
    public class Project_Repo : GenericRepository<Project>, IProject_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<Project> AppRead_WriteDbConn;


        public Project_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Project>(_context);
        }

        public IEnumerable<Project?> Project<T>(T? Entty)
        {
            string query = @"select ProjectId,Code,Name from Project where CompanyId=@CompanyId ORDER BY Name;";
            return AppRead_WriteDbConn.Query(query,Entty!);
        }

    }
}
