using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using Dapper;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.SqlClient;
using Z.Dapper.Plus;

namespace DAL.Repositories
{
	public class AppRead_WriteDbConn<T> : IAppRead_WriteDbConn<T>, IDisposable
	{
		private readonly DB_Context _context;
		private readonly IDbConnection Connection;
		public AppRead_WriteDbConn(DB_Context context)
		{
			_context = context;
			Connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString);
		}

		//public int? Bulk_Execute(string TableName, IList<T> T, IDbTransaction transaction = null!, CancellationToken cancellationToken = default)
		//{
		//	try
		//	{

		//		List<Account> Account = new List<Account>();

		//		//for (int i = 0; i < 200; i++)
		//		//{
		//		//	customers.Add(new Customer() { CustomerName = "ExampleBulkInsert", ContactName = "Example Name :" + i });
		//		//}


		//		DapperPlusManager.Entity<Account>.Table(TableName);

				

		//		//using (var connection = new SqlConnection(FiddleHelper.GetConnectionStringSqlServerW3Schools()))
		//		//{
		//		Connection.UseBulkOptions(options => options.BatchSize = 100).BulkInsert(T);
		//		//}

		//		//return Connection.Execute(sql, param, transaction);
		//		return 1;

		//	}
		//	catch (Exception)
		//	{
		//		throw;
		//	}

		//}


		/// <summary>
		/// Async
		/// </summary>
		/// <param name="sql"></param>
		/// <param name="param"></param>
		/// <param name="transaction"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>

		//public async Task<IEnumerable<T?>> QueryAsync<T>(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default)
		//{
		//    try
		//    {
		//        return (await Connection.QueryAsync<T?>(sql, param, transaction)).AsEnumerable();
		//    }
		//    catch (Exception)
		//    {
		//        throw;
		//    }

		//}
		//public async Task<T> QueryFirstOrDefaultAsync<T>(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default)
		//{
		//    try
		//    {
		//        return await Connection.QueryFirstOrDefaultAsync<T>(sql, param, transaction);
		//    }
		//    catch (Exception)
		//    {
		//        throw;
		//    }

		//}
		//public async Task<T?> QuerySingleAsync<T>(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default)
		//{
		//    try
		//    {
		//        return await Connection.QuerySingleAsync<T>(sql, param, transaction);
		//    }
		//    catch (Exception)
		//    {
		//        throw;
		//    }

		//}
		//public async Task<int?> ExecuteAsync(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default)
		//{
		//    try
		//    {
		//        return await Connection.ExecuteAsync(sql, param, transaction);
		//    }
		//    catch (Exception)
		//    {
		//        throw;
		//    }

		//}

		/// <summary>
		/// sync
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="sql"></param>
		/// <param name="param"></param>
		/// <param name="transaction"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public IEnumerable<T?> Query(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default)
		{
			try
			{
				return Connection.Query<T>(sql, param, transaction,commandTimeout:180).AsEnumerable();
			}
			catch (Exception)
			{
				throw;
			}

		}
		public T? QueryFirstOrDefault(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default)
		{
			try
			{
				return Connection.QueryFirstOrDefault<T>(sql, param, transaction);
			}
			catch (Exception)
			{
				throw;
			}

		}
		public T? QuerySingle(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default)
		{
			try
			{
				return Connection.QuerySingle<T>(sql, param, transaction, commandTimeout: 1000);
			}
			catch (Exception)
			{
				throw;
			}

		}
		public int? Execute(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default)
		{
			try
			{
				return Connection.Execute(sql, param, transaction, commandTimeout: 1000);
			}
			catch (Exception)
			{
				throw;
			}

		}







		public void Dispose()
		{
			Connection.Dispose();
		}
	}
}
