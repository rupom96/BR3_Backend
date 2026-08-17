using Microsoft.EntityFrameworkCore;


namespace DAL.DBContext
{
    public class dbConnstring
    {

        private readonly DB_Context _context;
        public dbConnstring(DB_Context context)
        {
            _context = context;

        }





        //    public static string Logging { get { return ConfigurationManager.ConnectionStrings["DB_ConnectionStringDal"].ConnectionString; } }
        //private string Sql_DBConString
        //{
        //    get
        //    {
        //        // var Constring = Configuration["ConnectionStrings:DefaultConnection"];

        //        //  string Constring = @"Server=198.74.125.148; Database=test3; User Id=khan12; Password=khan@123;";
        //        string Constring = @"Server=118.67.215.152; Database=test3; User Id=sa; Password=dbz@123#; ";

        //        //  string Constring = ConfigurationManager.ConnectionStrings["DB_ConnectionString"].ConnectionString;


        //        return Constring;
        //    }
        //}

        //public virtual string Sql_DBCon()
        //{
        //    //     var s = Logging;

        //    var configurationBuilder = new ConfigurationBuilder();
        //    var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
        //    configurationBuilder.AddJsonFile(path, false);

        //    var root = configurationBuilder.Build();
        //    var _sqlConnection = root.GetConnectionString("DefaultConnection");

        //    //var appSetting = root.GetSection("AppSettings");
        //    //var test = appSetting["AppName"];

        //    // var Constring = Configuration["ConnectionStrings:DefaultConnection"];
        //    //  return (Constring);


        //    return _sqlConnection;
        //}

        public virtual string Sql_DBCon()
        {

            System.Data.Common.DbConnection conn = _context.Database.GetDbConnection();
            string? _sqlConnection = conn?.ConnectionString;


            //var configurationBuilder = new ConfigurationBuilder();
            //var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            //configurationBuilder.AddJsonFile(path, false);

            //var root = configurationBuilder.Build();
            //var _sqlConnection = root.GetConnectionString("DefaultConnection");

            ////var appSetting = root.GetSection("AppSettings");
            ////var test = appSetting["AppName"];

            //// var Constring = Configuration["ConnectionStrings:DefaultConnection"];
            ////  return (Constring);


            return _sqlConnection!;
        }

    }
}
