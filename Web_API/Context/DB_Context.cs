
namespace WebApiCoreWithEF.Context
{
    using Microsoft.EntityFrameworkCore;
    using WebApiCoreWithEF.Models;

    public class DB_Context : DbContext
    {
        public DB_Context(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Area> Area { get; set; }
    }
}
