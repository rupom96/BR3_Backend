using System.Data;

namespace DAL.Interfaces
{
    public interface IAppRead_WriteDbConn<T>
    {

        //public Task<IEnumerable<T?>> QueryAsync<T>(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default);
        //public Task<T> QueryFirstOrDefaultAsync<T>(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default);
        //public Task<T?> QuerySingleAsync<T>(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default);
        //public Task<int?> ExecuteAsync(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default);

        /// <summary>
        /// ////
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="param"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>

        public IEnumerable<T?> Query(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default);
        public T? QueryFirstOrDefault(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default);
        public T? QuerySingle(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default);
        public int? Execute(string sql, object param = null!, IDbTransaction transaction = null!, CancellationToken cancellationToken = default);

    }
}
