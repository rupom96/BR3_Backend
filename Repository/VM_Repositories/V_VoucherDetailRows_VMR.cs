using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula.Functions;
using Repository.VM_Interface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.VM_Repositories
{
    public class V_VoucherDetailRows_VMR : GenericRepository<Voucher>, IV_VoucherDetailRows_VMR
    {
        
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<V_VoucherDetailRows_VM> AppRead_WriteDbConnVoucher;

        #region "Constructor"
        public V_VoucherDetailRows_VMR(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConnVoucher = new AppRead_WriteDbConn<V_VoucherDetailRows_VM>(_context);

        }
        #endregion "Constructor"

        private string sql = "";
        public IList<V_VoucherDetailRows_VM>? GetRowsByVoucherId(Voucher? Entity)
        {
            try
            {

                sql = @"SELECT VoucherDetailId, VoucherId, VoucherNo, AccountsId, AccountsName, BalanceType, ControlAccountId, ControlAccountName, ProjectId, ProjectCode, ProjectName, Particulars, Debit, Credit, EmployeeId, EmployeeName, SupplierId, SupplierName, LocationId, LocationName, BuyerId, BuyerName, BiznessEventTypeId, BiznessEventTypeName,DepartmentId, DepartmentName, AccountsAnalysis1Id,AccountsAnalysis2Id, DateOfEntry
                    FROM     V_VoucherDetailRows
                    WHERE  (VoucherId = @VoucherId) ORDER BY DateOfEntry ASC";

                return (IList<V_VoucherDetailRows_VM>)AppRead_WriteDbConnVoucher.Query(sql, Entity!);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<V_VoucherDetailRows_VM>? GetRowsByVoucherIds(VoucherVMMToFetchHeads? Entity)
        {
            try
            {

                //sql = @"SELECT VoucherDetailId, VoucherId, VoucherNo, AccountsId, AccountsName, BalanceType, ControlAccountId, ControlAccountName, ProjectId, ProjectCode, ProjectName, Particulars, Debit, Credit, EmployeeId, EmployeeName, SupplierId, SupplierName, LocationId, LocationName, BuyerId, BuyerName, BiznessEventTypeId, BiznessEventTypeName,DepartmentId, DepartmentName, AccountsAnalysis1Id,AccountsAnalysis2Id, DateOfEntry
                //    FROM     V_VoucherDetailRows
                //    WHERE  VoucherId in (
                //              SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                //              FROM (SELECT CAST('<x>' + REPLACE(@VoucherIds, ',', '</x><x>') + '</x>' AS xml) AS X) V
                //              CROSS APPLY V.X.nodes('/x') AS T(C)
                //            ) 
                //            ORDER BY DateOfEntry ASC";

                sql = @"EXEC dbo.GetVoucherDetailsByVoucherIds @VoucherIds";

                return (IList<V_VoucherDetailRows_VM>)AppRead_WriteDbConnVoucher.Query(sql, Entity!);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public IList<V_VoucherDetailRows_VM>? GetRowsByFilter(VoucherEdit_VM? Entity)
        {
            try
            {

                sql = @"SELECT VoucherDetailId, VoucherId, VoucherNo, Date, AccountsId, AccountsName,AccGroupId, AccGroupName, BalanceType,IdentificationType, ControlAccountId, ControlAccountName, ProjectId, ProjectCode, ProjectName, Particulars, Debit, Credit, EmployeeId, EmployeeName, SupplierId, SupplierName, LocationId, LocationName, BuyerId, BuyerName, BiznessEventTypeId, BiznessEventTypeName,DepartmentId, DepartmentName, AccountsAnalysis1Id,AccountsAnalysis2Id, DateOfEntry, Posted, Cancelled
                        FROM     V_VoucherDetailRows
                        WHERE (@VoucherType = 'All' OR @VoucherType = '' OR VoucherType IN (SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                                  FROM (SELECT CAST('<x>' + REPLACE(@VoucherType, ',', '</x><x>') + '</x>' AS xml) AS X) V
                                  CROSS APPLY V.X.nodes('/x') AS T(C)
                                 ))
						    AND (@AccountsIds = 'All' OR @AccountsIds = '' 
                            OR AccountsId
						    IN (
                                  SELECT LTRIM(RTRIM(T.C.value('.', 'nvarchar(100)')))
                                  FROM (SELECT CAST('<x>' + REPLACE(@AccountsIds, ',', '</x><x>') + '</x>' AS xml) AS X) V
                                  CROSS APPLY V.X.nodes('/x') AS T(C)
                                 ))
                            and Date Between @DateFrom and @DateTo
                            and (Cancelled IS NULL or Cancelled = 0)
                            Order By Date DESC;";

                return (IList<V_VoucherDetailRows_VM>)AppRead_WriteDbConnVoucher.Query(sql, Entity!);
            }
            catch (Exception)
            {
                throw;
            }
        }



        public IList<V_VoucherDetailRows_VM>? GetRowsByPrevVoucherId(Voucher? Entity)
        {
            try
            {

                sql = @"SELECT VoucherDetailId, VoucherId, VoucherNo, AccountsId, AccountsName, ControlAccountId, ControlAccountName, ProjectId, ProjectCode, ProjectName, Particulars, Debit, Credit, EmployeeId, EmployeeName, SupplierId, SupplierName, LocationId, LocationName, BuyerId, BuyerName,DateOfEntry
                    FROM     V_PrevVoucherDetailRows
                    WHERE  (VoucherId = @VoucherId) ORDER BY DateOfEntry ASC";

                return (IList<V_VoucherDetailRows_VM>)AppRead_WriteDbConnVoucher.Query(sql, Entity!);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<V_VoucherDetailRows_VM>? GetCounterAccHeadDetails(V_VoucherDetailRows_VM? Entity)
        {
            try
            {
                sql = @"SELECT  dbo.Accounts.AccountsId, dbo.Accounts.Name AS AccountsName, dbo.ControlAccount.ControlAccountId, dbo.ControlAccount.Name AS ControlAccountName
                        FROM     dbo.Accounts LEFT OUTER JOIN
                        dbo.ControlAccount ON dbo.Accounts.ControlAccountId = dbo.ControlAccount.ControlAccountId
                        WHERE  (dbo.Accounts.AccountsId = @AccountsId)";

                return (IList<V_VoucherDetailRows_VM>?)AppRead_WriteDbConnVoucher.Query(sql, Entity!);
            }
            catch (Exception)
            {
                throw;
            }
        }




    }
}
