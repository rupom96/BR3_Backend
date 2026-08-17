using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class PaymentMode_Repo : GenericRepository<PaymentMode>, IPaymentMode_Repo
    {
        private new readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<PaymentMode> AppRead_WriteDbConn;
        private readonly IAppRead_WriteDbConn<PaymentModeSetup_VM> AppRead_WriteDbConnPaymentModeSetupVM;



        public PaymentMode_Repo(DB_Context context) : base(context)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<PaymentMode>(_context);
            AppRead_WriteDbConnPaymentModeSetupVM = new AppRead_WriteDbConn<PaymentModeSetup_VM>(_context);
        }
        // GET
        public IList<PaymentMode?> GetPaymentModeByLocationId(PaymentMode? Entty)
        {
            string query = @"SELECT Name FROM PaymentMode where CompanyId=@CompanyId and Name <> '' and (CASE WHEN @locationId=0 or @locationId IS NULL THEN 1 WHEN LocationId = @locationId THEN 1 ELSE 0 END=1) and (ParentId IS NULL or ParentId=0) Group BY Name Order By Name";
            return (IList<PaymentMode?>)AppRead_WriteDbConn.Query(query, Entty!);
        }

        public IList<PaymentMode?> GetSubPaymentModeByLocationId(PaymentMode? Entty)
        {
            string query = @"SELECT PaymentMode.Name FROM PaymentMode LEFT JOIN PaymentMode AS PaymentMode_1 ON PaymentMode.ParentId = PaymentMode_1.PaymentModeId  where PaymentMode.CompanyId=@CompanyId and PaymentMode.Name <> '' and (CASE WHEN @LocationId=0 or @LocationId IS NULL THEN 1 WHEN PaymentMode.LocationId = @LocationId THEN 1 ELSE 0 END=1) and (PaymentMode.ParentId IS NOT NULL or PaymentMode.ParentId<>0) and PaymentMode_1.Name=@Name Group BY PaymentMode.Name Order By PaymentMode.Name";
            return (IList<PaymentMode?>)AppRead_WriteDbConn.Query(query, Entty!);
        }

        public IList<PaymentMode?> GetPaymentModeOptsAllLocation(PaymentMode? Entty)
        {
            string query = @"SELECT Name FROM PaymentMode where CompanyId=@CompanyId and Name <> '' and (ParentId IS NULL or ParentId=0) Group BY Name Order By Name";
            return (IList<PaymentMode?>)AppRead_WriteDbConn.Query(query, Entty!);
        }

        public IList<PaymentMode?> GetPaymentModesAll(PaymentMode? Entty)
        {
            string query = @"SELECT PaymentModeId, LocationId FROM PaymentMode where CompanyId=@CompanyId and Name=@Name and (ParentId IS NULL or ParentId=0)";
            return (IList<PaymentMode?>)AppRead_WriteDbConn.Query(query, Entty!);
        }

        public IList<PaymentModeSetup_VM?> GetSubPaymentModeOptsAllLocation(PaymentMode? Entty)
        {
            string query = @"SELECT PaymentMode.Name as SubPaymentModeName, PaymentMode_1.Name as PaymentModeName  FROM PaymentMode LEFT JOIN PaymentMode AS PaymentMode_1 ON PaymentMode.ParentId = PaymentMode_1.PaymentModeId  where PaymentMode.CompanyId=@CompanyId and PaymentMode.Name <> '' and (PaymentMode.ParentId IS NOT NULL or PaymentMode.ParentId<>0) Group BY PaymentMode.Name, PaymentMode_1.Name  Order By PaymentMode.Name";
            return (IList<PaymentModeSetup_VM?>)AppRead_WriteDbConnPaymentModeSetupVM.Query(query, Entty!);
        }

        public IList<PaymentModeSetup_VM?> GetPaymentModeSetupGridDataAll(PaymentMode? Entty)
        {
            string query = @"SELECT DISTINCT (CASE WHEN PaymentMode.ParentId IS NULL or PaymentMode.ParentId=0 THEN PaymentMode.Name ELSE PaymentMode_1.Name END) AS PaymentModeName,
                            (CASE
                            WHEN PaymentMode.ParentId IS NOT NULL THEN PaymentMode.Name ELSE NULL END) AS SubPaymentModeName, 
                            PaymentMode.BankId, REPLACE(REPLACE(REPLACE(Bank.BankName, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') as BankName, PaymentMode.CreditCardChargeP, BankExpense.POSMachineChargeP, BankExpense.CashBackAmount, PaymentMode.CompanyId
                            FROM     PaymentMode LEFT JOIN
                                              BankExpense ON PaymentMode.BankId = BankExpense.BankId LEFT JOIN
                                              Bank ON BankExpense.BankId = Bank.BankId LEFT JOIN
                                              PaymentMode AS PaymentMode_1 ON PaymentMode.ParentId = PaymentMode_1.PaymentModeId LEFT JOIN
				                              Location ON PaymentMode.LocationId= Location.LocationId
                            WHERE	 PaymentMode.CompanyId =@CompanyId ";
            return (IList<PaymentModeSetup_VM?>)AppRead_WriteDbConnPaymentModeSetupVM.Query(query, Entty!);
        }


        //POST
        public int? Update_PaymentModeBankIdWithNoPID(PaymentModeSetup_VM? obj) //paymentMode
        {
            string query = @"UPDATE PaymentMode
                                SET BankId = @BankId, CreditCardChargeP=@CreditCardChargeP
                                FROM     PaymentMode LEFT JOIN
                                                  
                                                  PaymentMode AS PaymentMode_1 ON PaymentMode.ParentId = PaymentMode_1.PaymentModeId 
                                WHERE			  PaymentMode.Name = @PaymentModeName
                                AND PaymentMode.CompanyId = @CompanyId and (PaymentMode.ParentId IS NULL OR PaymentMode.ParentId=0)";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }
        public int? Update_PaymentModeBankIdWithPID(PaymentModeSetup_VM? obj) //subPaymentMode
        {
            string query = @"UPDATE PaymentMode
                            SET BankId = @BankId, CreditCardChargeP=@CreditCardChargeP
                            FROM     PaymentMode LEFT JOIN
                                              
                                              PaymentMode AS PaymentMode_1 ON PaymentMode.ParentId = PaymentMode_1.PaymentModeId
                            WHERE			  PaymentMode_1.Name= @PaymentModeName AND PaymentMode.Name=@SubPaymentModeName
                            AND PaymentMode.CompanyId = @CompanyId and (PaymentMode.ParentId IS NOT NULL OR PaymentMode.ParentId<>0);";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }

        public int? Delete_PaymentModeBankIdWithNoPID(PaymentModeSetup_VM? obj) //paymentMode
        {
            string query = @"DELETE FROM PaymentMode
                                WHERE PaymentModeId IN (
                                Select PaymentMode.PaymentModeId From PaymentMode LEFT JOIN PaymentMode AS PaymentMode_1 ON PaymentMode.ParentId = PaymentMode_1.PaymentModeId 
                                WHERE PaymentMode.Name = @PaymentModeName
                                AND PaymentMode.CompanyId = @CompanyId and (PaymentMode.ParentId IS NULL OR PaymentMode.ParentId=0)
                                )";
            return AppRead_WriteDbConn.Execute(query, obj!);
        }
        public int? Delete_PaymentModeBankIdWithPID(PaymentModeSetup_VM? obj) //subPaymentMode
        {
            string query = @"DELETE FROM PaymentMode
                             WHERE PaymentModeId IN (
                             Select PaymentMode.PaymentModeId From PaymentMode LEFT JOIN PaymentMode AS PaymentMode_1 
                            ON                PaymentMode.ParentId = PaymentMode_1.PaymentModeId
                            WHERE			  PaymentMode_1.Name= @PaymentModeName AND PaymentMode.Name=@SubPaymentModeName
                            AND PaymentMode.CompanyId = @CompanyId and (PaymentMode.ParentId IS NOT NULL OR PaymentMode.ParentId<>0)   
                            )";

            return AppRead_WriteDbConn.Execute(query, obj!);
        }


        public int? Insert_PaymentMode(PaymentMode? obj)
        {
            string query = @"INSERT INTO PaymentMode
                  (Name, LocationId, CompanyId, DateOfEntry, EntryBy)
                  VALUES              
                  (@Name, @LocationId, @CompanyId, @DateOfEntry, @EntryBy)";
            
            return AppRead_WriteDbConn.Execute(query, obj!);
        }
        public int? Insert_SubPaymentMode(PaymentMode? obj)
        {
            string query = @"INSERT INTO PaymentMode
                  (Name, LocationId, CompanyId, DateOfEntry, EntryBy, ParentId)
                  VALUES              
                  (@Name, @LocationId, @CompanyId, @DateOfEntry, @EntryBy, @ParentId)";

            return AppRead_WriteDbConn.Execute(query, obj!);
        }
        public int? Update_PaymentMode(PaymentMode_VM? obj)
        {
            string query = @"Update PaymentMode set Name=@Name Where Name=@PrevName AND (PaymentMode.ParentId IS NULL or PaymentMode.ParentId=0) and CompanyId=@CompanyId";

            return AppRead_WriteDbConn.Execute(query, obj!);
        }
        public int? Update_SubPaymentMode(PaymentMode_VM? obj)
        {
            string query = @"UPDATE PaymentMode
                            SET Name=@Name, ParentId=@ParentId
                            FROM     PaymentMode LEFT JOIN

                                              PaymentMode AS PaymentMode_1 ON PaymentMode.ParentId = PaymentMode_1.PaymentModeId
                            WHERE			  PaymentMode_1.Name= @PrevParentName AND PaymentMode.Name=@PrevName
                            AND PaymentMode.CompanyId = @CompanyId and PaymentMode.LocationId=@LocationId and (PaymentMode.ParentId IS NOT NULL OR PaymentMode.ParentId<>0);";

            return AppRead_WriteDbConn.Execute(query, obj!);
        }

    }
}
