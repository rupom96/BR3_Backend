using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NPOI.POIFS.FileSystem;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Repository.Repositories
{
    public class ProductionPlant_Repo : GenericRepository<ProductionPlant>, IProductionPlant_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<ProductionPlant> AppRead_WriteDbConn;


        public ProductionPlant_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<ProductionPlant>(_context);
        }


        public IList<ProductionPlant> GetAllProductionPlants()
        {
            string query = @"select * from ProductionPlant ORDER BY PlantName";
            return (IList<ProductionPlant>)AppRead_WriteDbConn.Query(query);
        }
        public int? InsertProdPlant(ProductionPlant obj)
        {
            string query = @"insert into ProductionPlant
                            (PlantName, DateOfEntry)
                            VALUES
                            (@PlantName, @DateOfEntry)";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }
    }
}
