using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualBasic;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula.Functions;
using Repository.Interfaces;
using Repository.Repositories;
using Repository.VM_Interface;
using Repository.VM_Repositories;
using Service.Common_Service.IServices;
using Service.Common_Service.Services;
using Service.IServices;
using System;
using System.Collections.Generic;
using System.Globalization;

using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading;
using static Dapper.SqlMapper;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static Service.Common_Service.Enum_TypeData;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Service.Services
{
    public class Voucher_Svr : IVoucher_Svr
    {
        #region "Constructor"

        private readonly DB_Context _context;
        private readonly IAppRead_WriteDbConn<AllBuyerEmpSupLoc_VM> AppRead_WriteDbConn;
        private readonly IAccount_Repo _Account_Repo;
        private readonly IControlAccount_Repo<ControlAccount> _ControlAccount_Repo;
        private readonly IProject_Repo _Project_Repo;

        private readonly Voucher_Repo _Voucher_Repo;
        private readonly IVoucherDetail_Repo _VoucherDetail_Repo;
        private readonly IVoucherNo_Repo _VoucherNo_Repo;
        public IAutoVoucher_Generater_Svr _AutoVoucher { get; private set; }

        private readonly IAttachment_Data_Repo _AttachmentData_Repo;
        private readonly ILocation _Location_Repo;

        private readonly IV_VoucherDetailRows_VMR _V_VoucherDetailRows_VMR;

        private readonly ICashBankIdentification_Repo _CashBankIdentification_Repo;
        private readonly IBrfeature_Repo _Brfeature_Repo;
        private readonly IV_AnalysisGroupByAccId_VMRepo _V_AnalysisGroupByAccId_VMRepo;
        private readonly IAccountsAnalysisStakeholders_Repo _AccountsAnalysisStakeholders_Repo;

        private readonly IBuyer_Repo _Buyer_Repo;
        private readonly IAccountsAnalysisHead_Repo _AccountsAnalysisHead_Repo;
        private readonly ISupplier_Repo _Supplier_Repo;
        private readonly IEmployee_Repo _Employee_Repo;
        private readonly IPostedTransaction_Repo _PostedTransaction_Repo;
        private readonly IPaymentMode_Repo _PaymentMode_Repo;

        private readonly IChequeDetail_Repo _ChequeDetail_Repo;
        private readonly ISP_GetPreferencesFromVoucherMatchingDetail_VMRepo _SP_GetPreferencesFromVoucherMatchingDetail_VMRepo;

        private readonly IDepartment_Repo _Department_Repo;
        private readonly IBiznessEventType_Repo _BiznessEventType_Repo;



        public IBuyerEmpSupLoc_VMR<AllBuyerEmpSupLoc_VM> _BuyerEmpSupLoc_VMR { get; private set; }

        // Saiful on 13-Mar-2025  START //
        private readonly string _mediaFolderPath;
        private string fileName;
        private string filePath;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HttpRequest request;
        private readonly string baseUrl;
        // Saiful on 13-Mar-2025  END   //

        public Voucher_Svr(DB_Context context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            AppRead_WriteDbConn = new AppRead_WriteDbConn<AllBuyerEmpSupLoc_VM>(context);

            _Account_Repo = new Account_Repo(context);
            _ControlAccount_Repo = new ControlAccount_Repo<ControlAccount>(context);
            _Project_Repo = new Project_Repo(context);

            _Voucher_Repo = new Voucher_Repo(context);
            _VoucherDetail_Repo = new VoucherDetail_Repo(context);
            _VoucherNo_Repo = new VoucherNo_Repo(context);

            _AutoVoucher = new AutoVoucher_Generater_Svr(_context);

            _BuyerEmpSupLoc_VMR = new BuyerEmpSupLoc_VMR<AllBuyerEmpSupLoc_VM>(_context);

            _AttachmentData_Repo = new Attachment_Data_Repo(context);
            _V_VoucherDetailRows_VMR = new V_VoucherDetailRows_VMR(context);

            _CashBankIdentification_Repo = new CashBankIdentification_Repo(context);
            _Brfeature_Repo = new Brfeature_Repo(context);

            _V_AnalysisGroupByAccId_VMRepo = new V_AnalysisGroupByAccId_VMRepo(context);
            _AccountsAnalysisStakeholders_Repo = new AccountsAnalysisStakeholders_Repo(context);
            _Buyer_Repo = new Buyer_Repo(context);
            _AccountsAnalysisHead_Repo = new AccountsAnalysisHead_Repo(context);
            _Supplier_Repo = new Supplier_Repo(context);
            _Employee_Repo = new Employee_Repo(context);
            _Location_Repo = new Location_Repo(context);
            _PostedTransaction_Repo = new PostedTransaction_Repo(context);

            _PaymentMode_Repo = new PaymentMode_Repo(context);
            _ChequeDetail_Repo = new ChequeDetail_Repo(context);

            _SP_GetPreferencesFromVoucherMatchingDetail_VMRepo = new SP_GetPreferencesFromVoucherMatchingDetail_VMRepo(context);

            _Department_Repo = new Department_Repo(context);
            _BiznessEventType_Repo = new BiznessEventType_Repo(context);


        // Saiful on 13-Mar-2025  START //
        _mediaFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media_File");
            fileName = "";
            filePath = "";
            _httpContextAccessor = httpContextAccessor;
            request = _httpContextAccessor.HttpContext.Request;
            baseUrl = $"{request.Scheme}://{request.Host}{request.PathBase}";
            // Saiful on 13-Mar-2025  END //
        }

        #endregion

        public IList<Brfeature> GetBrFeatures(Brfeature? Entity)
        {
            return _Brfeature_Repo.GetBrFeatures(Entity!)!;
        }

        public IEnumerable<T?> GetAccountHead<T>(T? Entty)
        {
            return (IEnumerable<T?>)_Account_Repo.Account_Head<T?>(Entty).AsEnumerable();
        }
        public IEnumerable<T?> GetHeadByIdentificationType<T>(T? Entty)
        {
            return (IEnumerable<T?>)_Account_Repo.HeadByIdentificationType<T?>(Entty).AsEnumerable();
        }
        public IList<Account> GetAccHeadCashBankBoth<T>(T? Entty)
        {
            return (IList<Account>)_Account_Repo.HeadByBankCashBothType<T?>(Entty).AsEnumerable();
        }
        public IList<Account> HeadWithoutBankCash<T>(T? Entty)
        {
            return (IList<Account>)_Account_Repo.HeadWithoutBankCash<T?>(Entty).AsEnumerable();
        }
        public CashAndBankIdentification? GetCashBankIdentification<T>(T? Entty)
        {
            //return (IEnumerable<T?>)_CashBankIdentification_Repo.GetByIdentificationType(Entty!).AsEnumerable();
            return _CashBankIdentification_Repo.GetByIdentificationType<T?>(Entty);

        }

        public IList<CashAndBankIdentification?> GetCashBankRows(CashAndBankIdentification? Entity)
        {
            //return (IEnumerable<T?>)_CashBankIdentification_Repo.GetByIdentificationType(Entty!).AsEnumerable();
            return _CashBankIdentification_Repo.GetCashBankRows(Entity!);

        }

        public IEnumerable<T?> GetAllBuyerEmpSupLoc<T>(T? Entty)
        {
            return _BuyerEmpSupLoc_VMR.AllBuyerEmpSupLoc_VM_List<T?>(Entty).AsEnumerable();
        }

        public IEnumerable<T?> GetProject<T>(T? Entty)
        {
            return (IEnumerable<T?>)_Project_Repo.Project<T?>(Entty).AsEnumerable();

        }
        public IEnumerable<T?> GetControlAccount<T>(ControlAccount? Entty)
        {
            return (IEnumerable<T?>)_ControlAccount_Repo.ControlAccount(Entty!).AsEnumerable();
        }

        public VoucherAllTable_VM? GetVoucherAllInfo(VoucherAllTable_VM? Entity)
        {
            Entity!.Voucher = _Voucher_Repo.RowWithId(Entity!.Voucher);

            Entity!.V_VoucherDetailRows = _V_VoucherDetailRows_VMR.GetRowsByVoucherId(Entity!.Voucher!);

            Entity!.Attachment = new();
            if(Entity!.Voucher!.AttachmentId != null)
            {
                Entity!.Attachment!.AttachmentId = (Guid)Entity!.Voucher!.AttachmentId;
                Entity!.Attachment = _AttachmentData_Repo.RowsWithAttachId(Entity!.Attachment!);
            }


            //Entity!.Attachment = _AttachmentData_Repo.RowsWithAttachId(Entity!.Attachment!);
            Entity!.Location = new();
            Entity!.Location.LocationId = Entity!.Voucher!.LocationId;
            Entity!.Location = (Location?)_Location_Repo.GetLocationById(Entity!.Location);

            return Entity!;
        }
        public VoucherAllTable_VM? GetVoucherAllInfoFeatOn(VoucherAllTable_VM? Entity)
        {
            Entity!.Voucher = _Voucher_Repo.RowWithId(Entity!.Voucher);

            Entity!.V_VoucherDetailRows = _V_VoucherDetailRows_VMR.GetRowsByVoucherId(Entity!.Voucher!);
            foreach (var row in Entity!.V_VoucherDetailRows!)
            {

                //AccAnalysisId/accountHeadId diye frontend name er jonno AnalysisAccount1Name,InputName etc vorano
                if (row.AccountsAnalysis1Id != null && row.AccountsAnalysis1Id != 0)
                {
                    V_AnalysisGroupByAccIdMoreInfo_VM obj1 = new()
                    {
                        AccountsId = row.AccountsId,
                        AnalysisHeadId = row.AccountsAnalysis1Id,
                        LocationId = Entity.Voucher!.LocationId,
                        CompanyId = Entity!.Voucher!.CompanyId,
                    };
                    var resInfoAnalysis1 = _V_AnalysisGroupByAccId_VMRepo.GetSingleRowByAccHeadId(obj1);

                    if (resInfoAnalysis1!.Count > 0)
                    {
                        row.AccountsAnalysis1Name = resInfoAnalysis1![0].OptionName;
                        row.AccountsAnalysis1InputName = resInfoAnalysis1[0]!.InputName;
                    }

                }


                if (row.AccountsAnalysis2Id != null && row.AccountsAnalysis2Id != 0)
                {
                    V_AnalysisGroupByAccIdMoreInfo_VM obj2 = new()
                    {
                        AccountsId = row.AccountsId,
                        AnalysisHeadId = row.AccountsAnalysis2Id,
                        LocationId = Entity.Voucher!.LocationId,
                        CompanyId = Entity!.Voucher!.CompanyId,
                    };
                    var resInfoAnalysis2 = _V_AnalysisGroupByAccId_VMRepo.GetSingleRowByAccHeadId(obj2);
                    if (resInfoAnalysis2!.Count > 0)
                    {
                        row.AccountsAnalysis2Name = resInfoAnalysis2![0].OptionName;
                        row.AccountsAnalysis2InputName = resInfoAnalysis2[0]!.InputName;
                    }

                }

                //Assigning nameClues for each accounts id
                Account accObj = new()
                {
                    LocationId = Entity.Voucher!.LocationId,
                    CompanyId = Entity!.Voucher!.CompanyId,
                    AccountsId = (long)row.AccountsId!
                };

                row.NameClues = GetAllInputSetByAccId(accObj);
            }

            Entity!.Attachment = new();
            if (Entity!.Voucher!.AttachmentId != null)
            {
                Entity!.Attachment!.AttachmentId = (Guid)Entity!.Voucher!.AttachmentId;
                Entity!.Attachment = _AttachmentData_Repo.RowsWithAttachId(Entity!.Attachment!);

            }

            Entity!.Location = new();
            Entity!.Location.LocationId = Entity!.Voucher!.LocationId;
            Entity!.Location = (Location?)_Location_Repo.GetLocationById(Entity!.Location);

            return Entity!;
        }


        public IList<SP_GetPreferencesFromVoucherMatchingDetail_VM?> GetVoucherLCPreferenceFeatOn(SP_GetPreferencesFromVoucherMatchingDetail_VM? Entity)
        {


            //SP_GetPreferencesFromVoucherMatchingDetail_VM response = new();
            var response = _SP_GetPreferencesFromVoucherMatchingDetail_VMRepo.GetPreferences(Entity);

            foreach (var row in response)
            {

                ////Assigning nameClues for each accounts id
                //Account accObj = new()
                //{
                //    LocationId = (long)Entity!.LocationId!,
                //    CompanyId = (long)Entity!.CompanyId!,
                //    AccountsId = (long)row.AccountsId!
                //};

                //row.NameClues = GetAllInputSetByAccId(accObj);


                try
                {
                    //Assigning nameClues for each account's id
                    Account accObj = new()
                    {
                        LocationId = (long)Entity!.LocationId!,
                        CompanyId = (long)Entity!.CompanyId!,
                        AccountsId = (long)row.AccountsId!
                    };

                    row.NameClues = GetAllInputSetByAccId(accObj);
                }
                catch (Exception ex)
                {
                    // Handle the exception here, you might want to log it or perform some other action.
                    // For example, you can log the error:
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    // Or you can just continue to the next iteration:
                    continue;
                }


            }

            return response!;
        }

        public IList<SP_GetPreferencesFromVoucherMatchingDetail_VM?> GetVoucherEventPreferenceFeatOn(SP_GetPreferencesFromVoucherMatchingDetail_VM? Entity)
        {


            //SP_GetPreferencesFromVoucherMatchingDetail_VM response = new();
            var response = _SP_GetPreferencesFromVoucherMatchingDetail_VMRepo.GetPreferences(Entity);

            foreach (var row in response)
            {

                ////Assigning nameClues for each accounts id
                //Account accObj = new()
                //{
                //    LocationId = (long)Entity!.LocationId!,
                //    CompanyId = (long)Entity!.CompanyId!,
                //    AccountsId = (long)row.AccountsId!
                //};

                //row.NameClues = GetAllInputSetByAccId(accObj);


                try
                {
                    //Assigning nameClues for each account's id
                    Account accObj = new()
                    {
                        LocationId = (long)Entity!.LocationId!,
                        CompanyId = (long)Entity!.CompanyId!,
                        AccountsId = (long)row.AccountsId!
                    };

                    row.NameClues = GetAllInputSetByAccId(accObj);
                }
                catch (Exception ex)
                {
                    // Handle the exception here, you might want to log it or perform some other action.
                    // For example, you can log the error:
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    // Or you can just continue to the next iteration:
                    continue;
                }


            }

            return response!;
        }

        public VoucherAllTable_VM? PrevVouchfAllInfo4VouchAgVouch(VoucherAllTable_VM? Entity)
        {
            Entity!.Voucher = _Voucher_Repo.RowWithId(Entity!.Voucher);

            Entity!.V_VoucherDetailRows = _V_VoucherDetailRows_VMR.GetRowsByPrevVoucherId(Entity!.Voucher!);

            //List<string> fruits = new List<string> { "Apple", "Banana", "Orange", "Mango" };
            IList<V_VoucherDetailRows_VM> counterAccHeadRows = new List<V_VoucherDetailRows_VM>();

            foreach (var item in Entity!.V_VoucherDetailRows!.Select((element, index) => new { Element = element, Index = index }))
            {
                if (item.Element.CounterAccountsId > 0)
                {
                    V_VoucherDetailRows_VM TempEntity = new V_VoucherDetailRows_VM();
                    TempEntity.AccountsId = item.Element.CounterAccountsId;
                    V_VoucherDetailRows_VM tempCounterHeadRow = _V_VoucherDetailRows_VMR.GetCounterAccHeadDetails(TempEntity)![0];
                    //Entity!.V_VoucherDetailRows!.Add(temp[0]);
                    tempCounterHeadRow.ProjectId = item.Element.ProjectId;
                    tempCounterHeadRow.ProjectCode = item.Element.ProjectCode;
                    tempCounterHeadRow.ProjectName = item.Element.ProjectName;
                    tempCounterHeadRow.Particulars = item.Element.Particulars;

                    if (item.Element.Debit > 0)
                    {
                        tempCounterHeadRow.Credit = item.Element.Debit;
                    }
                    else if (item.Element.Credit > 0)
                    {
                        tempCounterHeadRow.Debit = item.Element.Credit;
                    }

                    tempCounterHeadRow.ProjectId = item.Element.ProjectId;

                    counterAccHeadRows.Add(tempCounterHeadRow);
                }
            }

            if (counterAccHeadRows.Count != 0)
            {
                foreach (var element in counterAccHeadRows)
                {
                    Entity!.V_VoucherDetailRows!.Add(element);
                }
            }

            Entity!.Attachment = new();
            if (Entity!.Voucher!.AttachmentId != null)
            {
                Entity!.Attachment!.AttachmentId = (Guid)Entity!.Voucher!.AttachmentId;
                Entity!.Attachment = _AttachmentData_Repo.RowsWithAttachId(Entity!.Attachment!);


            }

            Entity!.Location = new();
            Entity!.Location.LocationId = Entity!.Voucher!.LocationId;
            Entity!.Location = (Location?)_Location_Repo.GetLocationById(Entity!.Location);

            return Entity!;
        }

        public IList<VoucherPrevVouch_VM> GetPrevVouchNo(VoucherEdit_VM? Entty)
        {

            if (Entty!.LocationId == 0)
            {
                return _Voucher_Repo.GetPrevVouchNo(Entty!);
            }
            else
            {
                return _Voucher_Repo.GetPrevVouchNoWithLocation(Entty!);
            }
        }

        public IList<VoucherPrevVouch_VM> Get_PostedVouchersNoInterim(VoucherSearch_VM? Entty)
        {
            return _Voucher_Repo.Get_PostedVouchersNoInterim(Entty!);
        }

        public Voucher GetPrevVoucherNoById(Voucher? Entty)
        {
            return _Voucher_Repo.RowWithId(Entty);
        }

        public IList<RequiredInputInfos_VM> GetAllInputSetByAccId(Account? Entty)
        {
            V_AnalysisGroupByAccId_VM obj1 = new();
            obj1.AccountsId = Entty!.AccountsId;
            obj1.CompanyId = Entty.CompanyId;
            obj1.LocationId = Entty.LocationId;

            var inputSetCase1 = _V_AnalysisGroupByAccId_VMRepo.GetRowsByAccId(obj1)!;

            IList<RequiredInputInfos_VM> inputAllSets = new List<RequiredInputInfos_VM>();

            foreach (var row in inputSetCase1)
            {
                RequiredInputInfos_VM tempobj1 = new()
                {
                    InputName = row.Name,
                    QueryTable = "Accounts_AnalysisHead",
                    QueryField = "AnalysisGroupId",
                    QueryFieldVal = row.AnalysisGroupId,
                    LocationId = Entty.LocationId,
                    CompanyId = Entty.CompanyId,
                };
                inputAllSets.Add(tempobj1);
            }

            AccountsAnalysisStakeholders obj2 = new();
            obj2.AccountsId = Entty!.AccountsId;
            obj2.CompanyId = Entty.CompanyId;
            obj2.LocationId = Entty.LocationId;

            var inputSetCase2 = _AccountsAnalysisStakeholders_Repo.GetRowsByAccId(obj2);

            foreach (var row in inputSetCase2)
            {
                RequiredInputInfos_VM tempobj2 = new()
                {
                    InputName = row.DefaultGroup,
                    QueryTable = row.DefaultGroup,
                    QueryField = row.SubGroupName,
                    QueryFieldVal = row.SubGroupId,
                    LocationId = Entty.LocationId,
                    CompanyId = Entty.CompanyId,
                };
                inputAllSets.Add(tempobj2);
            }

            return inputAllSets!;

        }

        public IList<PerInputInfo_VM> GetAllAutoCompOpts(IList<RequiredInputInfos_VM> jsonObj)
        {
            IList<PerInputInfo_VM> result = new List<PerInputInfo_VM>();
            int analysisHeadLayerCount = 1;
            foreach (var row in jsonObj)
            {
                if (row!.QueryTable == "Buyer")
                {
                    if ((row!.QueryField == null || row!.QueryField == "") || (row!.QueryFieldVal == null || row!.QueryFieldVal == 0))
                    {
                        //all buyer fetch
                        PerInputInfo_VM tempobj = new();
                        tempobj.InputName = row.InputName;
                        tempobj.InputOptions = _Buyer_Repo.AllBuyerCustModel(row);

                        result.Add(tempobj);
                    }
                    else
                    {
                        PerInputInfo_VM tempobj = new();
                        tempobj.InputName = row.InputName;
                        tempobj.InputOptions = _Buyer_Repo.BuyerByDynamicField(row);

                        result.Add(tempobj);
                    }
                }
                else if (row!.QueryTable! == "Supplier")
                {
                    PerInputInfo_VM tempobj = new();
                    tempobj.InputName = row.InputName;
                    if ((row!.QueryField == null || row!.QueryField == "") || (row!.QueryFieldVal == null || row!.QueryFieldVal == 0))
                    {
                        //all supplier fetch
                        tempobj.InputOptions = _Supplier_Repo.AllSupplierCustModel(row);
                    }
                    else
                    {
                        tempobj.InputOptions = _Supplier_Repo.SupplierByDynamicField(row);
                    }
                    result.Add(tempobj);
                }
                else if (row!.QueryTable! == "Employee")
                {
                    PerInputInfo_VM tempobj = new();
                    tempobj.InputName = row.InputName;
                    if ((row!.QueryField == null || row!.QueryField == "") || (row!.QueryFieldVal == null || row!.QueryFieldVal == 0))
                    {
                        //all Employee fetch
                        tempobj.InputOptions = _Employee_Repo.AllEmployeeCustModel(row);
                    }
                    else
                    {
                        tempobj.InputOptions = _Employee_Repo.EmployeeByDynamicField(row);
                    }
                    result.Add(tempobj);
                }
                else if (row!.QueryTable! == "Location")
                {
                    PerInputInfo_VM tempobj = new();
                    tempobj.InputName = row.InputName;
                    if ((row!.QueryField == null || row!.QueryField == "") || (row!.QueryFieldVal == null || row!.QueryFieldVal == 0))
                    {
                        //all Location fetch
                        tempobj.InputOptions = _Location_Repo.AllLocationCustModel(row);
                    }
                    else
                    {
                        tempobj.InputOptions = _Location_Repo.LocationByDynamicField(row);
                    }
                    result.Add(tempobj);
                }
                else if (row!.QueryTable! == "Department")
                {
                    PerInputInfo_VM tempobj = new();
                    tempobj.InputName = row.InputName;
                    if ((row!.QueryField == null || row!.QueryField == "") || (row!.QueryFieldVal == null || row!.QueryFieldVal == 0))
                    {
                        //all Department fetch
                        tempobj.InputOptions = _Department_Repo.AllDepartmentCustModel(row);
                    }
                    else
                    {
                        tempobj.InputOptions = _Department_Repo.DepartmentByDynamicField(row);
                    }
                    result.Add(tempobj);
                }
                else if (row!.QueryTable! == "BiznessEventType")
                {
                    PerInputInfo_VM tempobj = new();
                    tempobj.InputName = row.InputName;
                    if ((row!.QueryField == null || row!.QueryField == "") || (row!.QueryFieldVal == null || row!.QueryFieldVal == 0))
                    {
                        //all BiznessEventType fetch
                        var tt = _BiznessEventType_Repo.AllBiznessEventTypeCustModel(row);
                        var yy = tempobj.InputOptions;
                        tempobj.InputOptions = _BiznessEventType_Repo.AllBiznessEventTypeCustModel(row);
                    }
                    else
                    {
                        tempobj.InputOptions = _BiznessEventType_Repo.BiznessEventTypeByDynamicField(row);
                    }
                    result.Add(tempobj);
                }
                else if (row!.QueryTable! == "Accounts_AnalysisHead")
                {
                    PerInputInfo_VM tempobj = new();
                    tempobj.InputName = row.InputName;
                    tempobj.InputOptions = _AccountsAnalysisHead_Repo.GetRowsByIdCustModel(row, analysisHeadLayerCount);

                    result.Add(tempobj);
                    analysisHeadLayerCount++;
                }
            }



            return result!;

        }

        public IList<VoucherPosting_VM>? Get_VouchersForPosting(VoucherEdit_VM entity)
        {

            IList<VoucherPosting_VM> vouchers = _Voucher_Repo.Get_VouchersForPosting(entity!)!;

            foreach (var voucher in vouchers)
            {
                voucher.VoucherDate = voucher.VoucherDateTime.ToString("dd/MM/yyyy"); // Output format: 07/18/2023
                voucher.VoucherTime = voucher!.VoucherDateTime!.ToString("hh:mm tt"); // Output format: 3:21:00 PM   
            }

            return vouchers!;
        }

        public IList<VoucherPosting_VM>? Get_VoucherForPostingByVoucherNo(VoucherEdit_VM entity)
        {

            IList<VoucherPosting_VM> vouchers = _Voucher_Repo.Get_VoucherForPostingByVoucherNo(entity!)!;

            foreach (var voucher in vouchers)
            {
                voucher.VoucherDate = voucher.VoucherDateTime.ToString("dd/MM/yyyy"); // Output format: 07/18/2023
                voucher.VoucherTime = voucher!.VoucherDateTime!.ToString("hh:mm tt"); // Output format: 3:21:00 PM   
            }

            return vouchers!;
        }

        public IList<VoucherPosting_VM>? Get_VouchersForApproval(VoucherEdit_VM entity)
        {

            IList<VoucherPosting_VM> vouchers = _Voucher_Repo.Get_VouchersForApproval(entity!)!;

            foreach (var voucher in vouchers)
            {
                voucher.VoucherDate = voucher.VoucherDateTime.ToString("dd/MM/yyyy"); // Output format: 07/18/2023
                voucher.VoucherTime = voucher!.VoucherDateTime!.ToString("hh:mm tt"); // Output format: 3:21:00 PM   
            }

            return vouchers!;
        }

        public IList<PaymentMode>? Get_PaymentModeOpts(PaymentMode entity)
        {

            IList<PaymentMode>? paymentModeOpts = _PaymentMode_Repo.GetPaymentModeByLocationId(entity!)!;

            return paymentModeOpts!;
        }

        public IList<PaymentMode>? Get_SubPaymentModeOpts(PaymentMode entity)
        {

            IList<PaymentMode>? paymentModeOpts = _PaymentMode_Repo.GetSubPaymentModeByLocationId(entity!)!;

            return paymentModeOpts!;
        }


        public IList<ChequeDetail>? Get_AuthorizationNoOpts()
        {

            IList<ChequeDetail>? authorizationNoOpts = _ChequeDetail_Repo.GetAllUniqueAuthorizationNo()!;

            return authorizationNoOpts!;
        }

        

        public IList<Voucher>? Get_VoucherTypes()
        {
            return _Voucher_Repo.Get_VoucherTypes();
        }



        public async Task<Voucher_VM> PostVoucherAsync<T>(Voucher_VM? Entty)
        {
            try
            {

                BiznessEventTypeDetail? BiznessEventTypeDetail_Obj = new();
                BiznessEvent? BiznessEvent_Obj = new();

                Entty!.Voucher!.Date = Convert.ToDateTime(Entty.voucherDate, CultureInfo.InvariantCulture);


                await CreateVoucerNoAsync(Entty);

                //dv, jv, cv kortesi, ghetis type er code, instructed by sir- 12th Nov,2023
                if ( Entty.VoucherType!="" && Entty.VoucherType != null)
                {
                    //Entty.VoucherNo!.VoucherNo1
                    // Find the position of the first hyphen
                    var voucherNoString = Entty.VoucherNo!.VoucherNo1;
                    int indexOfHyphen = voucherNoString!.IndexOf('-');

                    if (indexOfHyphen != -1 && indexOfHyphen < voucherNoString.Length)
                    {
                        // Replace the substring up to the first hyphen with the new value (x)
                        string output = Entty.VoucherType + voucherNoString.Substring(indexOfHyphen);

                        Entty.VoucherNo!.VoucherNo1 = output;
                    }
                }

                CreateVoucher(Entty);

                CreateVoucherDetail(Entty);

                if (Entty.Attachment != null)
                {
                    PostAttachmentsData_List(Entty);
                }
                
                return Entty!;
            }
            catch (Exception)
            {
                throw;
            }

            #region /* definition of 'createVoucherNo', 'CreateVoucher', 'CreateVoucherDetail', 'PostAttachmentsData_List' to fill up necessary infos of the models and to insert into voucher, voucherNo, voucherDetail, Attachment table */ 
            async Task CreateVoucerNoAsync(Voucher_VM Entty)
            {
                //var username = Entty.UserInfos!.UserName!;

                Entty!.VoucherNo = await _AutoVoucher.GetVoucerNoAsync("Voucher", 1, Entty.UserInfos!.CompanyId!, Entty.UserInfos!.LocationId!, Entty.UserInfos!.UserName!);

                if (Entty!.VoucherNo!.VoucherNoId == 0)
                {
                    int _VoucherNo = (int)_VoucherNo_Repo.VoucherNo_Insert<VoucherNo>(Entty.VoucherNo)!;
                }
                else
                {
                    int _VoucherNo = (int)_VoucherNo_Repo.VoucherNo_Update<VoucherNo>(Entty.VoucherNo)!;
                }
            }

            void CreateVoucher(Voucher_VM Entty)
            {
                Entty.Voucher!.Date = Convert.ToDateTime(Entty.voucherDate, CultureInfo.InvariantCulture);
                //Entty.Voucher!.PreparedBy = (long)Entty.UserInfos!.EmployeeId!;
                Entty.Voucher!.PreparedBy = (long)Entty.UserInfos!.SecurityUserId!; //replaced EmployeeId by SecurityUserId by sir's order

                //Entty.Voucher!.PostedBy = Entty.UserInfos!.SecurityUserId;

                Entty.Voucher!.CompanyId = Entty.UserInfos!.CompanyId;
                Entty.Voucher!.ProjectId = Entty.VoucherDetail![0].ProjectId;
                Entty.Voucher!.CurrencyRate = 1;

                Entty.Voucher!.VoucherId = Guid.NewGuid();
                Entty.Voucher!.VoucherNo = Entty.VoucherNo!.VoucherNo1;
                if(Entty.VoucherType=="" || Entty.VoucherType == null) //jodi voucher er type frontend/controller theke na ashe tahole last voucher er initial nibe, jeita nobin vai er kora
                {
                    Entty.Voucher!.VoucherType = Entty.VoucherNo.Initial;
                }
                else
                {
                    Entty.Voucher!.VoucherType = Entty.VoucherType;
                }
                Entty.Voucher!.Posted = false;
                Entty.Voucher!.Approved = false;
                //Entty.Voucher!.PostingDate = DateTime.Now;
                //Entty.Voucher!.PostingDate = DateTime.Now;

                Entty.Voucher!.AttachmentId = (Entty.Attachment !=null && Entty.Attachment.AttachmentData_List!.Count() != 0)? Guid.NewGuid() : null;

                int voucher_ = (int)_Voucher_Repo.Voucher_Insert<Voucher>(Entty.Voucher)!;

                //if the new voucher that is ought to be saved has a previous/earlier voucher id, that means that earlier voucher has to be interim closed yes, on the save of the new voucher
                if (Entty.Voucher!.EarlierVoucherId != null)
                {
                    if (Entty.Voucher!.EarlierVoucherId != Guid.Empty)
                    {
                        Voucher obj = new Voucher();
                        obj.VoucherId = (Guid)Entty.Voucher!.EarlierVoucherId!;
                        obj.InterimClosed = 'Y';
                        int PrevVoucher_ = (int)_Voucher_Repo.PrevVoucher_InterimYesUpdate<Voucher>(obj)!;
                    }
                }

            }

            void CreateVoucherDetail(Voucher_VM Entty)
            {
                foreach (var VoucherDetail_ in Entty!.VoucherDetail!)
                {
                    VoucherDetail_.VoucherDetailId = Guid.NewGuid();
                    VoucherDetail_.VoucherId = Entty.Voucher!.VoucherId;
                    // DateOfEntry non-nullable — FE na pathale 0001 ashe (SQL datetime invalid).
                    // Year>=1753 mane FE valid pathaise (grid sequence +ms) → oitai rakhi; na hole auto Voucher.Date.
                    if (VoucherDetail_.DateOfEntry.Year < 1753)
                    {
                        VoucherDetail_.DateOfEntry = Entty.Voucher!.Date;
                    }
                    int VoucherDetailS_ = (int)_VoucherDetail_Repo.VoucherDetail_Insert<VoucherDetail>(VoucherDetail_)!;
                }
            }

            void PostAttachmentsData_List(Voucher_VM Entty)
            {
                if (Entty!.Attachment!= null && Entty!.Attachment!.AttachmentData_List != null && Entty.Voucher!.AttachmentId !=null)
                {

                    string folderLink = Path.Combine(Entty.Attachment!.AttachmentURL!, "Media_File");

                    if (!(Directory.Exists(folderLink)))
                    {
                        // Try to create the directory.
                        Directory.CreateDirectory(folderLink);
                    }

                    var index = 0;
                    foreach (var AttachmentData_ in Entty!.Attachment!.AttachmentData_List!)
                    {
                        byte[] imageBytes = Convert.FromBase64String(AttachmentData_.FileBase64!);

                        AttachmentData_.Reference = "";
                        AttachmentData_.AttachmentId = (Guid)Entty.Voucher!.AttachmentId;
                        AttachmentData_.EntryBy = (int)Entty!.UserInfos!.EmployeeId!;
                        // Added by Saiful On 17-Mar-2025 START
                        fileName = Entty.Voucher!.VoucherNo! + "_" + AttachmentData_.FileName + "(" + index + ")" + "." + AttachmentData_.AttachmentType;
                        AttachmentData_.FileName = fileName;
                        filePath = Path.Combine(_mediaFolderPath, fileName);
                        var relativeUrl = "/Media_File" + "/" + fileName;
                        var fullUrl = baseUrl + relativeUrl;
                        AttachmentData_.AttachmentURL = fullUrl;
                        // Added by Saiful On 17-Mar-2025 END
                        /// AttachmentData_.AttachmentURL = Path.Combine(Entty.HostEnvirment!.ContentRootPath.ToString(),"Media_File", AttachmentData_.FileName!);

                        int AttachmentInsertionAssurance = (int)_AttachmentData_Repo.Post_Attchments(AttachmentData_)!;


                        //-----Starts---------checking if the attachment is in b64 or link
                        bool isBase64 = false;
                        try
                        {
                            byte[] buffer = Convert.FromBase64String(AttachmentData_.FileBase64!);
                            isBase64 = true;
                        }
                        catch (FormatException)
                        {
                            // The input string is not Base64 encoded
                            isBase64 = false;
                        }

                        if (isBase64)
                        {
                            File.WriteAllBytes(filePath, imageBytes); // Saiful on 13-Mar-2025

                            // The input string is Base64 encoded
                            //File.WriteAllBytes(AttachmentData_.AttachmentURL, Convert.FromBase64String(AttachmentData_.FileBase64!));
                        }
                        else
                        {
                            try
                            {

                                // The input string is not Base64 encoded
                                byte[] attachData;
                                using (WebClient webClient = new WebClient())
                                {
                                    attachData = webClient.DownloadData(AttachmentData_.FileBase64!);
                                }

                                AttachmentData_.FileBase64 = Convert.ToBase64String(attachData);
                                File.WriteAllBytes(AttachmentData_.AttachmentURL, Convert.FromBase64String(AttachmentData_.FileBase64!));

                            }
                            catch (Exception ex)
                            {
                                //throw ex;
                            }

                        }
                        //-----finishes-------checking if the attachment is in b64 or link
                        index++;
                    }

                }

            }

            #endregion
        }

        public async Task<Voucher_VM> PostVoucherLCAsync<T>(Voucher_VM? Entty)
        {
            try
            {

                BiznessEventTypeDetail? BiznessEventTypeDetail_Obj = new();
                BiznessEvent? BiznessEvent_Obj = new();

                Entty!.Voucher!.Date = Convert.ToDateTime(Entty.voucherDate, CultureInfo.InvariantCulture);


                await CreateVoucerNoAsync(Entty);

                //dv, jv, cv kortesi, ghetis type er code, instructed by sir- 12th Nov,2023
                if (Entty.VoucherType != "" && Entty.VoucherType != null)
                {
                    //Entty.VoucherNo!.VoucherNo1
                    // Find the position of the first hyphen
                    var voucherNoString = Entty.VoucherNo!.VoucherNo1;
                    int indexOfHyphen = voucherNoString!.IndexOf('-');

                    if (indexOfHyphen != -1 && indexOfHyphen < voucherNoString.Length)
                    {
                        // Replace the substring up to the first hyphen with the new value (x)
                        string output = Entty.VoucherType + voucherNoString.Substring(indexOfHyphen);

                        Entty.VoucherNo!.VoucherNo1 = output;
                    }
                }

                CreateVoucher(Entty);

                CreateVoucherDetail(Entty);

                if (Entty.Attachment != null)
                {
                    PostAttachmentsData_List(Entty);
                }

                return Entty!;
            }
            catch (Exception)
            {
                throw;
            }

            #region /* definition of 'createVoucherNo', 'CreateVoucher', 'CreateVoucherDetail', 'PostAttachmentsData_List' to fill up necessary infos of the models and to insert into voucher, voucherNo, voucherDetail, Attachment table */ 
            async Task CreateVoucerNoAsync(Voucher_VM Entty)
            {
                //var username = Entty.UserInfos!.UserName!;

                Entty!.VoucherNo = await _AutoVoucher.GetVoucerNoAsync("Voucher", 1, Entty.UserInfos!.CompanyId!, Entty.UserInfos!.LocationId!, Entty.UserInfos!.UserName!);

                if (Entty!.VoucherNo!.VoucherNoId == 0)
                {
                    int _VoucherNo = (int)_VoucherNo_Repo.VoucherNo_Insert<VoucherNo>(Entty.VoucherNo)!;
                }
                else
                {
                    int _VoucherNo = (int)_VoucherNo_Repo.VoucherNo_Update<VoucherNo>(Entty.VoucherNo)!;
                }
            }

            void CreateVoucher(Voucher_VM Entty)
            {
                Entty.Voucher!.Date = Convert.ToDateTime(Entty.voucherDate, CultureInfo.InvariantCulture);
                //Entty.Voucher!.PreparedBy = (long)Entty.UserInfos!.EmployeeId!;
                Entty.Voucher!.PreparedBy = (long)Entty.UserInfos!.SecurityUserId!; //replaced EmployeeId by SecurityUserId by sir's order

                //Entty.Voucher!.PostedBy = Entty.UserInfos!.SecurityUserId;

                Entty.Voucher!.CompanyId = Entty.UserInfos!.CompanyId;
                Entty.Voucher!.ProjectId = 1;
                Entty.Voucher!.CurrencyRate = 1;

                Entty.Voucher!.VoucherId = Guid.NewGuid();
                Entty.Voucher!.VoucherNo = Entty.VoucherNo!.VoucherNo1;
                if (Entty.VoucherType == "" || Entty.VoucherType == null) //jodi voucher er type frontend/controller theke na ashe tahole last voucher er initial nibe, jeita nobin vai er kora
                {
                    Entty.Voucher!.VoucherType = Entty.VoucherNo.Initial;
                }
                else
                {
                    Entty.Voucher!.VoucherType = Entty.VoucherType;
                }
                Entty.Voucher!.Posted = false;
                Entty.Voucher!.Approved = false;
                //Entty.Voucher!.PostingDate = DateTime.Now;
                //Entty.Voucher!.PostingDate = DateTime.Now;

                Entty.Voucher!.AttachmentId = Guid.NewGuid();

                int voucher_ = (int)_Voucher_Repo.Voucher_Insert<Voucher>(Entty.Voucher)!;

                //if the new voucher that is ought to be saved has a previous/earlier voucher id, that means that earlier voucher has to be interim closed yes, on the save of the new voucher
                if (Entty.Voucher!.EarlierVoucherId != null)
                {
                    if (Entty.Voucher!.EarlierVoucherId != Guid.Empty)
                    {
                        Voucher obj = new Voucher();
                        obj.VoucherId = (Guid)Entty.Voucher!.EarlierVoucherId!;
                        obj.InterimClosed = 'Y';
                        int PrevVoucher_ = (int)_Voucher_Repo.PrevVoucher_InterimYesUpdate<Voucher>(obj)!;
                    }
                }

            }

            void CreateVoucherDetail(Voucher_VM Entty)
            {
                foreach (var VoucherDetail_ in Entty!.VoucherDetail!)
                {
                    VoucherDetail_.VoucherDetailId = Guid.NewGuid();
                    VoucherDetail_.VoucherId = Entty.Voucher!.VoucherId;
                    // DateOfEntry non-nullable — FE na pathale 0001 ashe (SQL datetime invalid).
                    // Year>=1753 mane FE valid pathaise (grid sequence +ms) → oitai rakhi; na hole auto Voucher.Date.
                    if (VoucherDetail_.DateOfEntry.Year < 1753)
                    {
                        VoucherDetail_.DateOfEntry = Entty.Voucher!.Date;
                    }

                    int VoucherDetailS_ = (int)_VoucherDetail_Repo.VoucherDetail_InsertForLC<VoucherDetail>(VoucherDetail_)!;

                }
            }

            void PostAttachmentsData_List(Voucher_VM Entty)
            {
                if (Entty!.Attachment != null && Entty!.Attachment!.AttachmentData_List != null && Entty.Voucher!.AttachmentId != null)
                {

                    string folderLink = Path.Combine(Entty.Attachment!.AttachmentURL!, "Media_File");

                    if (!(Directory.Exists(folderLink)))
                    {
                        // Try to create the directory.
                        Directory.CreateDirectory(folderLink);
                    }

                    var index = 0;
                    foreach (var AttachmentData_ in Entty!.Attachment!.AttachmentData_List!)
                    {
                        AttachmentData_.Reference = "";
                        AttachmentData_.AttachmentId = (Guid)Entty.Voucher!.AttachmentId;
                        AttachmentData_.EntryBy = (int)Entty!.UserInfos!.EmployeeId!;
                        AttachmentData_.FileName = Entty.Voucher!.VoucherNo! + "(" + index + ")" + AttachmentData_.FileName;
                        AttachmentData_.AttachmentURL = Path.Combine(Entty.Attachment!.AttachmentURL!, "Media_File", AttachmentData_.FileName!);

                        /// AttachmentData_.AttachmentURL = Path.Combine(Entty.HostEnvirment!.ContentRootPath.ToString(),"Media_File", AttachmentData_.FileName!);

                        int AttachmentInsertionAssurance = (int)_AttachmentData_Repo.Post_Attchments(AttachmentData_)!;


                        //-----Starts---------checking if the attachment is in b64 or link
                        bool isBase64 = false;
                        try
                        {
                            byte[] buffer = Convert.FromBase64String(AttachmentData_.FileBase64!);
                            isBase64 = true;
                        }
                        catch (FormatException)
                        {
                            // The input string is not Base64 encoded
                            isBase64 = false;
                        }

                        if (isBase64)
                        {
                            // The input string is Base64 encoded
                            File.WriteAllBytes(AttachmentData_.AttachmentURL, Convert.FromBase64String(AttachmentData_.FileBase64!));
                        }
                        else
                        {
                            try
                            {

                                // The input string is not Base64 encoded
                                byte[] attachData;
                                using (WebClient webClient = new WebClient())
                                {
                                    attachData = webClient.DownloadData(AttachmentData_.FileBase64!);
                                }

                                AttachmentData_.FileBase64 = Convert.ToBase64String(attachData);
                                File.WriteAllBytes(AttachmentData_.AttachmentURL, Convert.FromBase64String(AttachmentData_.FileBase64!));

                            }
                            catch (Exception ex)
                            {
                                //throw ex;
                            }

                        }
                        //-----finishes-------checking if the attachment is in b64 or link
                        index++;
                    }

                }

            }

            #endregion
        }
        public async Task<Voucher_VM> PostVoucherEventAsync<T>(Voucher_VM? Entty)
        {
            try
            {

                BiznessEventTypeDetail? BiznessEventTypeDetail_Obj = new();
                BiznessEvent? BiznessEvent_Obj = new();

                Entty!.Voucher!.Date = Convert.ToDateTime(Entty.voucherDate, CultureInfo.InvariantCulture);


                await CreateVoucerNoAsync(Entty);

                //dv, jv, cv kortesi, ghetis type er code, instructed by sir- 12th Nov,2023
                if (Entty.VoucherType != "" && Entty.VoucherType != null)
                {
                    //Entty.VoucherNo!.VoucherNo1
                    // Find the position of the first hyphen
                    var voucherNoString = Entty.VoucherNo!.VoucherNo1;
                    int indexOfHyphen = voucherNoString!.IndexOf('-');

                    if (indexOfHyphen != -1 && indexOfHyphen < voucherNoString.Length)
                    {
                        // Replace the substring up to the first hyphen with the new value (x)
                        string output = Entty.VoucherType + voucherNoString.Substring(indexOfHyphen);

                        Entty.VoucherNo!.VoucherNo1 = output;
                    }
                }

                CreateVoucher(Entty);

                CreateVoucherDetail(Entty);

                if (Entty.Attachment != null)
                {
                    PostAttachmentsData_List(Entty);
                }

                return Entty!;
            }
            catch (Exception)
            {
                throw;
            }

            #region /* definition of 'createVoucherNo', 'CreateVoucher', 'CreateVoucherDetail', 'PostAttachmentsData_List' to fill up necessary infos of the models and to insert into voucher, voucherNo, voucherDetail, Attachment table */ 
            async Task CreateVoucerNoAsync(Voucher_VM Entty)
            {
                //var username = Entty.UserInfos!.UserName!;

                Entty!.VoucherNo = await _AutoVoucher.GetVoucerNoAsync("Voucher", 1, Entty.UserInfos!.CompanyId!, Entty.UserInfos!.LocationId!, Entty.UserInfos!.UserName!);

                if (Entty!.VoucherNo!.VoucherNoId == 0)
                {
                    int _VoucherNo = (int)_VoucherNo_Repo.VoucherNo_Insert<VoucherNo>(Entty.VoucherNo)!;
                }
                else
                {
                    int _VoucherNo = (int)_VoucherNo_Repo.VoucherNo_Update<VoucherNo>(Entty.VoucherNo)!;
                }
            }

            void CreateVoucher(Voucher_VM Entty)
            {
                Entty.Voucher!.Date = Convert.ToDateTime(Entty.voucherDate, CultureInfo.InvariantCulture);
                //Entty.Voucher!.PreparedBy = (long)Entty.UserInfos!.EmployeeId!;
                Entty.Voucher!.PreparedBy = (long)Entty.UserInfos!.SecurityUserId!; //replaced EmployeeId by SecurityUserId by sir's order

                //Entty.Voucher!.PostedBy = Entty.UserInfos!.SecurityUserId;

                Entty.Voucher!.CompanyId = Entty.UserInfos!.CompanyId;
                Entty.Voucher!.ProjectId = Entty.VoucherDetail![0].ProjectId;
                Entty.Voucher!.CurrencyRate = 1;

                Entty.Voucher!.VoucherId = Guid.NewGuid();
                Entty.Voucher!.VoucherNo = Entty.VoucherNo!.VoucherNo1;
                if (Entty.VoucherType == "" || Entty.VoucherType == null) //jodi voucher er type frontend/controller theke na ashe tahole last voucher er initial nibe, jeita nobin vai er kora
                {
                    Entty.Voucher!.VoucherType = Entty.VoucherNo.Initial;
                }
                else
                {
                    Entty.Voucher!.VoucherType = Entty.VoucherType;
                }
                Entty.Voucher!.Posted = false;
                Entty.Voucher!.Approved = false;
                //Entty.Voucher!.PostingDate = DateTime.Now;
                //Entty.Voucher!.PostingDate = DateTime.Now;

                Entty.Voucher!.AttachmentId = Guid.NewGuid();

                int voucher_ = (int)_Voucher_Repo.Voucher_Insert<Voucher>(Entty.Voucher)!;

                //if the new voucher that is ought to be saved has a previous/earlier voucher id, that means that earlier voucher has to be interim closed yes, on the save of the new voucher
                if (Entty.Voucher!.EarlierVoucherId != null)
                {
                    if (Entty.Voucher!.EarlierVoucherId != Guid.Empty)
                    {
                        Voucher obj = new Voucher();
                        obj.VoucherId = (Guid)Entty.Voucher!.EarlierVoucherId!;
                        obj.InterimClosed = 'Y';
                        int PrevVoucher_ = (int)_Voucher_Repo.PrevVoucher_InterimYesUpdate<Voucher>(obj)!;
                    }
                }

            }

            void CreateVoucherDetail(Voucher_VM Entty)
            {
                foreach (var VoucherDetail_ in Entty!.VoucherDetail!)
                {
                    VoucherDetail_.VoucherDetailId = Guid.NewGuid();
                    VoucherDetail_.VoucherId = Entty.Voucher!.VoucherId;
                    // DateOfEntry non-nullable — FE na pathale 0001 ashe (SQL datetime invalid).
                    // Year>=1753 mane FE valid pathaise (grid sequence +ms) → oitai rakhi; na hole auto Voucher.Date.
                    if (VoucherDetail_.DateOfEntry.Year < 1753)
                    {
                        VoucherDetail_.DateOfEntry = Entty.Voucher!.Date;
                    }
                    VoucherDetail_.BiznessEventName = Entty.BiznessEventName;

                    int VoucherDetailS_ = (int)_VoucherDetail_Repo.VoucherDetail_InsertForEvent<VoucherDetail>(VoucherDetail_)!;

                }
            }

            void PostAttachmentsData_List(Voucher_VM Entty)
            {
                if (Entty!.Attachment != null && Entty!.Attachment!.AttachmentData_List != null && Entty.Voucher!.AttachmentId != null)
                {

                    string folderLink = Path.Combine(Entty.Attachment!.AttachmentURL!, "Media_File");

                    if (!(Directory.Exists(folderLink)))
                    {
                        // Try to create the directory.
                        Directory.CreateDirectory(folderLink);
                    }

                    var index = 0;
                    foreach (var AttachmentData_ in Entty!.Attachment!.AttachmentData_List!)
                    {
                        AttachmentData_.Reference = "";
                        AttachmentData_.AttachmentId = (Guid)Entty.Voucher!.AttachmentId;
                        AttachmentData_.EntryBy = (int)Entty!.UserInfos!.EmployeeId!;
                        AttachmentData_.FileName = Entty.Voucher!.VoucherNo! + "(" + index + ")" + AttachmentData_.FileName;
                        AttachmentData_.AttachmentURL = Path.Combine(Entty.Attachment!.AttachmentURL!, "Media_File", AttachmentData_.FileName!);

                        /// AttachmentData_.AttachmentURL = Path.Combine(Entty.HostEnvirment!.ContentRootPath.ToString(),"Media_File", AttachmentData_.FileName!);

                        int AttachmentInsertionAssurance = (int)_AttachmentData_Repo.Post_Attchments(AttachmentData_)!;


                        //-----Starts---------checking if the attachment is in b64 or link
                        bool isBase64 = false;
                        try
                        {
                            byte[] buffer = Convert.FromBase64String(AttachmentData_.FileBase64!);
                            isBase64 = true;
                        }
                        catch (FormatException)
                        {
                            // The input string is not Base64 encoded
                            isBase64 = false;
                        }

                        if (isBase64)
                        {
                            // The input string is Base64 encoded
                            File.WriteAllBytes(AttachmentData_.AttachmentURL, Convert.FromBase64String(AttachmentData_.FileBase64!));
                        }
                        else
                        {
                            try
                            {

                                // The input string is not Base64 encoded
                                byte[] attachData;
                                using (WebClient webClient = new WebClient())
                                {
                                    attachData = webClient.DownloadData(AttachmentData_.FileBase64!);
                                }

                                AttachmentData_.FileBase64 = Convert.ToBase64String(attachData);
                                File.WriteAllBytes(AttachmentData_.AttachmentURL, Convert.FromBase64String(AttachmentData_.FileBase64!));

                            }
                            catch (Exception ex)
                            {
                                //throw ex;
                            }

                        }
                        //-----finishes-------checking if the attachment is in b64 or link
                        index++;
                    }

                }

            }

            #endregion
        }
        public async Task<Voucher_VM> UpdateVoucherAsync<T>(Voucher_VM? Entty)
        {
            try
            {



                //----[Fuctionalities for deleting PostedTransaction then again creating PostedTransaction if the voucher is already Posted, means if I am editing a posted voucher]----

                Voucher? tempVoucherObj = new Voucher();
                tempVoucherObj = _Voucher_Repo.RowWithId(Entty!.Voucher);
                //Entty.Voucher.Posted = tempVoucherObj.Posted;
                //uporer 3line e dekhtesi, jei voucher Update niye kaaj kortesi oita posted chilo kina


                if (tempVoucherObj.Posted == true && Entty!.VoucherDetail!.Count != 0)
                {

                    //delete postedTransactionRows of this voucher

                    PostedTransaction_VM? tempObj = new PostedTransaction_VM();
                    tempObj.VoucherId = tempVoucherObj.VoucherId;

                    int VoucherDetailS_ = (int)_PostedTransaction_Repo.PostedTransaction_Delete(tempObj)!;
                }
                ////
                

                //----[Fuctionalities for VoucherTable(edit aarki)]----
                //if (Entty!.Voucher!.VoucherId != Guid.Empty && Entty!.Voucher!.ReferenceNo != null)
                if (Entty!.Voucher!.VoucherId != Guid.Empty)

                {
                    //if (Entty.Attachment ==null || Entty.Attachment.AttachmentData_List == null || Entty.Attachment.AttachmentData_List.Count()==0)
                    //{
                    //    Entty.Voucher.AttachmentId= null;
                    //}
                    //else
                    //{
                        Entty.Voucher.AttachmentId = Entty.Voucher.AttachmentId != null ? Entty.Voucher.AttachmentId : Entty.Attachment!.AttachmentData_List!.Count()>0 ? Guid.NewGuid() : null;
                    //}

                    //update voucher table ON THAT ROW
                    int voucher_ = (int)_Voucher_Repo.Voucher_Update<Voucher>(Entty.Voucher)!;
                }

                //----[Fuctionalities for VoucherDetails update/delete/insert(edit aarki)]----
                if (Entty!.VoucherDetail!.Count != 0)
                {
                    foreach (var VoucherDetail_ in Entty!.VoucherDetail!)   //jodi voucher detail rows thake
                    {
                        if (VoucherDetail_.VoucherDetailId != Guid.Empty && VoucherDetail_.AccountsId != 0) //UPDATE
                        {
                            //update voucherDetailRow
                            int VoucherDetailS_ = (int)_VoucherDetail_Repo.VoucherDetail_Update<VoucherDetail>(VoucherDetail_)!;
                        }
                        else if (VoucherDetail_.VoucherDetailId != Guid.Empty && VoucherDetail_.AccountsId == 0) //DELETE
                        {
                            //delete voucherDetailRow
                            int VoucherDetailS_ = (int)_VoucherDetail_Repo.VoucherDetail_Delete<VoucherDetail>(VoucherDetail_)!;
                        }
                        else if (VoucherDetail_.VoucherDetailId == Guid.Empty && VoucherDetail_.AccountsId != 0) //INSERT
                        {
                            //insert voucherDetailRow
                            VoucherDetail_.VoucherDetailId = Guid.NewGuid();
                            VoucherDetail_.VoucherId = Entty.Voucher!.VoucherId;
                            // DateOfEntry non-nullable — FE na pathale 0001 ashe (SQL datetime invalid).
                            // Year>=1753 mane FE valid pathaise (grid sequence +ms) → oitai rakhi; na hole auto Now.
                            if (VoucherDetail_.DateOfEntry.Year < 1753)
                            {
                                VoucherDetail_.DateOfEntry = DateTime.Now;
                            }

                            int VoucherDetailS_ = (int)_VoucherDetail_Repo.VoucherDetail_Insert<VoucherDetail>(VoucherDetail_)!;
                        }
                    }
                }
                //----[Fuctionalities for attachment insert/delete(edit aarki)]----

                if (Entty!.Attachment != null && Entty.Voucher!.AttachmentId != null)
                {
                    if (Entty!.Attachment!.AttachmentData_List != null)
                    {
                        if (Entty!.Attachment!.AttachmentData_List!.Count != 0)     //jodi attachments thake
                        {
                            int index = 0;
                            foreach (var perAttachment in Entty!.Attachment!.AttachmentData_List!)
                            {
                                if (perAttachment.AutoSL != 0 && string.IsNullOrEmpty(perAttachment.FileBase64!)) //DELETE
                                {
                                    //delete that attachment
                                    int DeletationAssurance = (int)_AttachmentData_Repo.Delete_Attachments(perAttachment)!;

                                    //then delete file from source
                                    perAttachment.AttachmentURL = Path.Combine(Entty.Attachment!.AttachmentURL!, "Media_File", perAttachment.FileName!);
                                    if (File.Exists(perAttachment.AttachmentURL))
                                    {
                                        File.Delete(perAttachment.AttachmentURL);
                                    }
                                }


                                else if (perAttachment.AutoSL == 0 && !(string.IsNullOrEmpty(perAttachment.FileBase64!))) //INSERT
                                {
                                    //insert that attachment voucherDetailRow
                                    string folderLink = Path.Combine(Entty.Attachment!.AttachmentURL!, "Media_File");

                                    if (!(Directory.Exists(folderLink)))
                                    {
                                        // Try to create the directory.
                                        Directory.CreateDirectory(folderLink);
                                    }
                                    byte[] imageBytes = Convert.FromBase64String(perAttachment.FileBase64!);

                                    perAttachment.Reference = "";
                                    perAttachment.AttachmentId = (Guid)Entty.Voucher!.AttachmentId;
                                    perAttachment.EntryBy = (int)Entty!.UserInfos!.EmployeeId!;

                                    fileName = Entty.Voucher!.VoucherNo! + "_" + perAttachment.FileName + "(" + index + ")" + "." + perAttachment.AttachmentType;
                                    perAttachment.FileName = fileName;

                                    //perAttachment.FileName = Entty.Voucher!.VoucherNo! + "(" + index + ")" + perAttachment.FileName;
                                    filePath = Path.Combine(_mediaFolderPath, fileName);
                                    var relativeUrl = "/Media_File" + "/" + fileName;
                                    var fullUrl = baseUrl + relativeUrl;
                                    perAttachment.AttachmentURL = fullUrl;
                                    //perAttachment.AttachmentURL = Path.Combine(Entty.Attachment!.AttachmentURL!, "Media_File", perAttachment.FileName!);

                                    /// AttachmentData_.AttachmentURL = Path.Combine(Entty.HostEnvirment!.ContentRootPath.ToString(),"Media_File", AttachmentData_.FileName!);

                                    int AttachmentInsertionAssurance = (int)_AttachmentData_Repo.Post_Attchments(perAttachment)!;


                                    File.WriteAllBytes(filePath, imageBytes); // Saiful on 13-Mar-2025

                                    //File.WriteAllBytes(perAttachment.AttachmentURL, Convert.FromBase64String(perAttachment.FileBase64!));
                                }
                                index++;
                            }

                        }
                    }

                }

                //----[Fuctionalities creating PostedTransaction if the voucher is already Posted, means if I am editing a posted voucher]----
                if (tempVoucherObj.Posted == true && Entty!.VoucherDetail!.Count != 0)
                {

                    //then, insert postedTransaction again
                    int PostedTransactionAssuarance = 0;
                    int voucherTableUpdatePosting = 0;

                    foreach (var perRow in Entty!.VoucherDetail)
                    {

                        if (!(perRow.VoucherDetailId != Guid.Empty && perRow.AccountsId == 0)) //maane aami to delete update create shob patahaisi, delete er row gula obviously baad jaabe in creating posted transaction
                        {
                            PostedTransaction_VM? rowsToInsertPostTrans = new PostedTransaction_VM();

                            rowsToInsertPostTrans.VoucherId = tempVoucherObj.VoucherId;
                            rowsToInsertPostTrans.VoucherDetailId = perRow.VoucherDetailId;
                            rowsToInsertPostTrans.Date = tempVoucherObj.Date;
                            rowsToInsertPostTrans.AccountsId = perRow.AccountsId;
                            rowsToInsertPostTrans.Amount = GetAmountForInsertPostedTransationFromVoucher(perRow.BalanceType, perRow.Credit, perRow.Debit);
                            rowsToInsertPostTrans.BalanceType = perRow.BalanceType;
                            rowsToInsertPostTrans.CompanyId = Entty!.UserInfos!.CompanyId;
                            rowsToInsertPostTrans.EnteredBy = Entty!.UserInfos!.SecurityUserId;
                            rowsToInsertPostTrans.DateOfEntry = DateTime.Now;
                            rowsToInsertPostTrans.CurrencyRate = tempVoucherObj.CurrencyRate;
                            rowsToInsertPostTrans.LocationId = tempVoucherObj.LocationId;
                            PostedTransactionAssuarance = (int)_PostedTransaction_Repo.PostedTransaction_Insert(rowsToInsertPostTrans)!;

                        }

                    }
                    Entty!.Voucher!.Posted = true;
                    Entty.Voucher.PostedBy = Entty!.UserInfos!.SecurityUserId;
                    Entty.Voucher.PostingDate = DateTime.Now;
                    voucherTableUpdatePosting = (int)_Voucher_Repo.Voucher_Posting(Entty.Voucher)!;

                }

                return Entty!;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public async Task<SendVouchers_VM> VoucherPostingAsync<T>(SendVouchers_VM? Entty)
        {
            try
            {

                int PostedTransactionAssuarance = 0;
                int voucherTableUpdatePosting = 0;
                foreach (var row in Entty!.Voucher!)
                {
                    IList<PostedTransaction_VM>? rowsToInsertPostTrans = _Voucher_Repo.Get_VoucherInfoForPostedTrans(row);
                    foreach (var perRow in rowsToInsertPostTrans!)
                    {
                        perRow.Amount = GetAmountForInsertPostedTransationFromVoucher(perRow.BalanceType, perRow.Credit, perRow.Debit);
                        perRow.CompanyId = Entty!.UserInfos!.CompanyId;
                        perRow.EnteredBy = Entty!.UserInfos!.SecurityUserId;
                        perRow.DateOfEntry = DateTime.Now;

                        PostedTransactionAssuarance = (int)_PostedTransaction_Repo.PostedTransaction_Insert(perRow)!;
                        //RUPOM SHOULD START CODING HERE
                    }
                    row.Posted = true;
                    row.PostedBy = Entty!.UserInfos!.SecurityUserId;
                    row.PostingDate = DateTime.Now;
                    voucherTableUpdatePosting = (int)_Voucher_Repo.Voucher_Posting(row)!;
                }
                return Entty!;


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public async Task<SendVouchers_VM> VoucherPostingAgainForAPostedVoucherAsync<T>(SendVouchers_VM? Entty)
        {
            try
            {

                int PostedTransactionAssuarance = 0;
                int voucherTableUpdatePosting = 0;
                foreach (var row in Entty!.Voucher!)
                {
                    IList<PostedTransaction_VM>? rowsToInsertPostTrans = _Voucher_Repo.Get_VoucherInfoForPostedTrans(row);
                    foreach (var perRow in rowsToInsertPostTrans!)
                    {
                        perRow.Amount = GetAmountForInsertPostedTransationFromVoucher(perRow.BalanceType, perRow.Credit, perRow.Debit);
                        perRow.CompanyId = Entty!.UserInfos!.CompanyId;
                        perRow.EnteredBy = Entty!.UserInfos!.SecurityUserId;
                        perRow.DateOfEntry = DateTime.Now;

                        PostedTransactionAssuarance = (int)_PostedTransaction_Repo.PostedTransaction_Insert(perRow)!;
                        //RUPOM SHOULD START CODING HERE
                    }
                    row.Posted = true;
                    row.PostedBy = Entty!.UserInfos!.SecurityUserId;
                    row.PostingDate = DateTime.Now;
                    voucherTableUpdatePosting = (int)_Voucher_Repo.Voucher_Posting(row)!;
                }
                return Entty!;


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<SendVouchers_VM> VoucherPostingLCBr24Async<T>(SendVouchers_VM? Entty)
        {
            try
            {

                int PostedTransactionAssuarance = 0;
                int voucherTableUpdatePosting = 0;
                foreach (var row in Entty!.Voucher!)
                {
                    IList<PostedTransaction_VM>? rowsToInsertPostTrans = _Voucher_Repo.Get_VoucherInfoForPostedTrans(row);
                    foreach (var perRow in rowsToInsertPostTrans!)
                    {
                        perRow.Amount = GetAmountForInsertPostedTransationFromVoucher(perRow.BalanceType, perRow.Credit, perRow.Debit);
                        perRow.CompanyId = Entty!.UserInfos!.CompanyId;
                        perRow.EnteredBy = Entty!.UserInfos!.SecurityUserId;
                        perRow.DateOfEntry = DateTime.Now;

                        PostedTransactionAssuarance = (int)_PostedTransaction_Repo.PostedTransaction_Insert(perRow)!;
                        //RUPOM SHOULD START CODING HERE
                    }
                    row.Posted = true;
                    row.PostedBy = Entty!.UserInfos!.SecurityUserId;
                    row.PostingDate = DateTime.Now;
                    voucherTableUpdatePosting = (int)_Voucher_Repo.Voucher_Posting(row)!;
                }

                return Entty!;


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public double? GetAmountForInsertPostedTransationFromVoucher(string? BalanceType, double? Credit, double? Debit)
        {
            double? amount = 0;

            if (BalanceType=="Debit")
            {
                if (Debit != 0)
                {
                    amount = Debit;
                }
                else if (Credit != 0)
                {
                    amount = -(Credit);
                }
            }
            else if (BalanceType=="Credit")
            {
                if (Debit != 0)
                {
                    amount = -(Debit);
                }
                else if (Credit != 0)
                {
                    amount = Credit;
                }
            }
            return amount;
        }

        public async Task<SendVouchers_VM> VoucherApprovalAsync<T>(SendVouchers_VM? Entty)
        {
            try
            {
                int voucherTableUpdateApproving = 0;
                foreach (var row in Entty!.Voucher!)
                {
                    row.Approved = true;
                    row.ApprovedBy = Entty!.UserInfos!.SecurityUserId;
                    row.ApprovedDate = DateTime.Now;
                    voucherTableUpdateApproving = (int)_Voucher_Repo.Voucher_Approval(row)!;
                }
                return Entty!;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
