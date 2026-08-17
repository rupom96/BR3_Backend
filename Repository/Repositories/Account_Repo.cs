using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Dapper;
using Repository.Interfaces;


namespace Repository.Repositories
{
    public class Account_Repo : GenericRepository<Account>, IAccount_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<Account> AppRead_WriteDbConn;
        //private readonly IAppRead_WriteDbConn<AccountCustom_VM> AppRead_WriteDbConnForAccCustVM;



        public Account_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<Account>(_context);
            //AppRead_WriteDbConnForAccCustVM = new AppRead_WriteDbConn<AccountCustom_VM>(_context);
        }

        public IEnumerable<Account?> Account_List<T>(T? Entty)
        {
            string query = @"SELECT * FROM Accounts";

            //   return _GenericRepository.Query(query).AsEnumerable();

            return AppRead_WriteDbConn.Query(query);
        }
        public IEnumerable<Account?> Account_Head<T>(T? Entty)
        {
            //string query = @"select Name,AccountsId, ControlAccountId from dbo.Accounts where Accounts.CompanyId=@CompanyId and Accounts.LocationId=@LocationId ORDER BY Name";
            string query = @"select Name,AccountsId, ControlAccountId, BalanceType from dbo.Accounts where Accounts.CompanyId=@CompanyId ORDER BY Name";


            return AppRead_WriteDbConn.Query(query, Entty!);
        }

        public IEnumerable<Account?> Account_HeadsOfSomeVouchers(VoucherVMMToFetchHeads? Entty)
        {
            //var tt = new List<string>();
            //var eventIds = Entty!.VoucherIds?.Split(',') ?? Array.Empty<string>();

            //string query = @"select Name,AccountsId, ControlAccountId from dbo.Accounts where Accounts.CompanyId=@CompanyId and Accounts.LocationId=@LocationId ORDER BY Name";
            //      string query = @"select DISTINCT Accounts.Name,Accounts.AccountsId, Accounts.ControlAccountId, Accounts.BalanceType from Accounts left join VoucherDetail on VoucherDetail.AccountsId=Accounts.AccountsId where Accounts.CompanyId=@CompanyId AND 
            //                  (@VoucherIds = '0' OR @VoucherIds = '' 
            //                  OR VoucherDetail.VoucherId
            //IN (
            //                        SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
            //                        FROM (SELECT CAST('<x>' + REPLACE(@VoucherIds, ',', '</x><x>') + '</x>' AS xml) AS X) V
            //                        CROSS APPLY V.X.nodes('/x') AS T(C)
            //                       ))  ORDER BY Name";




            string query = "";
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", Entty!.CompanyId);

            if (Entty!.VoucherIds == "0" || Entty!.VoucherIds == "")
            {
                query = @"SELECT DISTINCT 
                                Accounts.Name,
                                Accounts.AccountsId,
                                Accounts.ControlAccountId,
                                Accounts.BalanceType
                             FROM Accounts where Accounts.CompanyId=@CompanyId ORDER BY Name";
            }


            else { 

            var eventIds = Entty!.VoucherIds?
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            ?? Array.Empty<string>();

                                     query = @"SELECT DISTINCT 
                                            Accounts.Name,
                                            Accounts.AccountsId,
                                            Accounts.ControlAccountId,
                                            Accounts.BalanceType
                                         FROM Accounts 
                                         LEFT JOIN VoucherDetail 
                                            ON VoucherDetail.AccountsId = Accounts.AccountsId 
                                         WHERE Accounts.CompanyId = @CompanyId
                                           AND (@VoucherIds = '0' OR @VoucherIds = '' 
                                                OR VoucherDetail.VoucherId IN ({0})) 
                                         ORDER BY Name";

                                    // Build placeholders @p0,@p1,@p2,...
                                    var inClause = string.Join(",", eventIds.Select((_, i) => $"@p{i}"));
                                    query = string.Format(query, inClause);

                                    // Build parameter object
                                   
                                    parameters.Add("@VoucherIds", Entty.VoucherIds ?? "0");

                                    // Add IN() values
                                    for (int i = 0; i < eventIds.Length; i++)
                                    {
                                        parameters.Add($"@p{i}", eventIds[i]);
                                    }

            }
            //var result = AppRead_WriteDbConn.Query(query, parameters);
            return AppRead_WriteDbConn.Query(query, parameters!);
        }
        public IEnumerable<Account?> HeadByIdentificationType<T>(T? Entty)
        {
            //string query = @"select Name,AccountsId, ControlAccountId from dbo.Accounts where CompanyId=@CompanyId and LocationId=@LocationId and SubsidiaryAccountId=@SubsidiaryAccountId and ControlAccountId=@ControlAccountId and Name <> '' and AccountsId is not null ORDER BY NAME";
            string query = @"select Name,AccountsId, ControlAccountId, BalanceType from dbo.Accounts where CompanyId=@CompanyId and SubsidiaryAccountId=@SubsidiaryAccountId and ControlAccountId=@ControlAccountId and Name <> '' and AccountsId is not null ORDER BY NAME";

            return AppRead_WriteDbConn.Query(query, Entty!);
        }
        public IList<Account> HeadByBankCashBothType<T>(T? Entty)
        {
            //string query = @"select Name,AccountsId, ControlAccountId from dbo.Accounts where CompanyId=@CompanyId and LocationId=@LocationId and (SubsidiaryAccountId=@SubsidiaryAccountIdBank or SubsidiaryAccountId=@SubsidiaryAccountIdCash) and (ControlAccountId=@ControlAccountIdBank or ControlAccountId=@ControlAccountIdCash) and Name <> '' and AccountsId is not null ORDER BY Name";
            //string query = @"select Name,AccountsId, ControlAccountId from dbo.Accounts where CompanyId=@CompanyId and (SubsidiaryAccountId=@SubsidiaryAccountIdBank or SubsidiaryAccountId=@SubsidiaryAccountIdCash) and (ControlAccountId=@ControlAccountIdBank or ControlAccountId=@ControlAccountIdCash) and Name <> '' and AccountsId is not null ORDER BY Name";
            string query = @"select Name,AccountsId, ControlAccountId, BalanceType from dbo.Accounts where CompanyId=@CompanyId and (SubsidiaryAccountId in @SubsidiaryAccountIdsBank or SubsidiaryAccountId in @SubsidiaryAccountIdsCash) and (ControlAccountId in @ControlAccountIdsBank or ControlAccountId in @ControlAccountIdsCash) and Name <> '' and AccountsId is not null ORDER BY Name";

            return (IList<Account>)AppRead_WriteDbConn.Query(query, Entty!);
        }

        public IList<Account> HeadWithoutBankCash<T>(T? Entty)
        {
            //string query = @"select Name,AccountsId, ControlAccountId from dbo.Accounts where CompanyId=@CompanyId and LocationId=@LocationId and (SubsidiaryAccountId<>@SubsidiaryAccountIdBank and SubsidiaryAccountId<>@SubsidiaryAccountIdCash) and (ControlAccountId<>@ControlAccountIdBank and ControlAccountId<>@ControlAccountIdCash) and Name <> '' and AccountsId is not null ORDER BY Name";
            string query = @"select Name,AccountsId, ControlAccountId, BalanceType from dbo.Accounts where CompanyId=@CompanyId and (SubsidiaryAccountId<>@SubsidiaryAccountIdBank and SubsidiaryAccountId<>@SubsidiaryAccountIdCash) and (ControlAccountId<>@ControlAccountIdBank and ControlAccountId<>@ControlAccountIdCash) and Name <> '' and AccountsId is not null ORDER BY Name";

            return (IList<Account>)AppRead_WriteDbConn.Query(query, Entty!);
        }

    }
}
