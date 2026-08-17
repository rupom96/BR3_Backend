using Dapper;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;

namespace DAL.DBContext
{
    public class Dapper_Conn : dbConnstring
    {
        public Dapper_Conn(DB_Context context) : base(context)
        {
        }

        // https://www.learndapper.com/parameters
        // var parameters = new { UserName = username, Password = password };
        //    var parameters = new DynamicParameters({ 
        //    Beginning_Date = new DateTime(2017, 1, 1),
        //    Ending_Date = new DateTime(2017, 12, 31)
        //});


        public List<dynamic> GetData_ObjList(string sql, object parameters)
        {
            try
            {
                using IDbConnection db = new SqlConnection(Sql_DBCon());
                return db.Query(sql, new DynamicParameters(parameters)).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<dynamic> GetData_ObjList(string sql)
        {
            try
            {
                using IDbConnection db = new SqlConnection(Sql_DBCon());
                return db.Query(sql).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<T> GetData_ObjList<T>(string sql, object parameters)
        {
            try
            {
                using IDbConnection db = new SqlConnection(Sql_DBCon());
                db.Open();
                List<T> d = db.Query<T>(sql, new DynamicParameters(parameters)).ToList();
                db.Close();
                return d;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<T> GetData_ObjList<T>(string sql)
        {
            try
            {
                using IDbConnection db = new SqlConnection(Sql_DBCon());
                db.Open();
                return db.Query<T>(sql).ToList();
            }
            catch (Exception)
            {
                throw;
            }

        }



        public int DprExecute_Return(string SqlQue)
        {
            using SqlConnection conn = new(Sql_DBCon());
            conn.Open();
            using SqlTransaction tran = conn.BeginTransaction();
            try
            {
                int RetunRows = conn.QuerySingle<int>(SqlQue, transaction: tran);
                tran.Commit();
                return RetunRows;
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }

        }

        public int DprExecute_Return(string SqlQue, object parameters)
        {
            using SqlConnection conn = new(Sql_DBCon());
            conn.Open();
            using SqlTransaction tran = conn.BeginTransaction();
            try
            {
                parameters = new DynamicParameters(parameters);
                int RetunRows = conn.QuerySingle<int>(SqlQue, parameters, transaction: tran);
                tran.Commit();
                return RetunRows;
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }




        //--------------------insert/update/delte------Query------------------------------------------------------------------------------



        public int DprExecute(string SqlQue)
        {
            using TransactionScope scope = new();
            try
            {
                using SqlConnection con = new(Sql_DBCon());
                con.Open();
                return con.Execute(SqlQue);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                scope.Complete();
            }
        }


        public int DprExecute(string SqlQue, object parameters)
        {
            using SqlConnection conn = new(Sql_DBCon());
            conn.Open();
            using SqlTransaction tran = conn.BeginTransaction();
            try
            {
                return conn.Execute(SqlQue, new DynamicParameters(parameters), transaction: tran);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
            finally
            {
                tran.Commit();
            }

        }



        public IList<T> GetData_ObjList<T>(string sql, object parameters, SqlConnection conn, SqlTransaction tran)
        {
            try
            {
                return conn.Query<T>(sql, new DynamicParameters(parameters), transaction: tran).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }



        public static int DprExecute_Return(string sqlQuery, object parameters, SqlConnection conn, SqlTransaction tran)
        {
            try
            {
                sqlQuery += @" (SELECT CAST(SCOPE_IDENTITY() as int))";
                return conn.QuerySingle<int>(sqlQuery, new DynamicParameters(parameters), transaction: tran);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int DprExecute_Return(string sqlQuery, SqlConnection conn, SqlTransaction tran)
        {
            try
            {
                return conn.Execute(sqlQuery, transaction: tran);

            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int DprExecute(string sqlQuery, object parameters, SqlConnection conn, SqlTransaction tran)
        {
            try
            {
                return conn.Execute(sqlQuery, new DynamicParameters(parameters), transaction: tran);

            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int DprExecute(string sqlQuery, SqlConnection conn, SqlTransaction tran)
        {
            try
            {
                return conn.Execute(sqlQuery, transaction: tran);
            }
            catch (Exception)
            {
                throw;
            }
        }



        /// <summary>
        /// ex: 
        //  var p = new DynamicParameters();
        // p.Add("@StartDate", startTime);
        // p.Add("@EndDate", endTime);    

        //-------------------------------StoredProcedure-----sp--Query----------With Paramiter List-------------------------------------------------------
        public IEnumerable<T> DprQ_SPObj<T>(string SqlQue, SqlParameter _SqlParameter)
        {
            using TransactionScope scope = new();
            using SqlConnection connection = new(Sql_DBCon());
            connection.Open();
            IEnumerable<T> affectedRows = connection.Query<T>(SqlQue, _SqlParameter, commandType: CommandType.StoredProcedure);
            scope.Complete();
            connection.Close();
            return affectedRows.ToList();
        }

        /// <summary>
        /// ex: 
        //  var p = new DynamicParameters();
        // p.Add("@StartDate", startTime);
        // p.Add("@EndDate", endTime);    
        //---------------------------StoredProcedure---sp------Execute-----------With Paramiter List---- insert ------------------------------------------------------
        public string DprExeSPMany(string SqlQue, SqlParameter _SqlParameter)
        {
            using TransactionScope scope = new();
            using SqlConnection connection = new(Sql_DBCon());
            connection.Open();
            int affectedRows = connection.Execute(SqlQue, _SqlParameter, commandType: CommandType.StoredProcedure);
            scope.Complete();
            connection.Close();
            return affectedRows.ToString();
        }


        //public async Task<T> GetProductAsync(string productId)
        //{
        //    using (_db)
        //    {
        //        return await _db.QueryFirstOrDefaultAsync<Product>("usp_GetProduct", new { id = productId },
        //            commandType: CommandType.StoredProcedure);
        //    }
        //}





    }
}
