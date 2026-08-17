using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.VMModel;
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
using System.Globalization;

using System.IO;
using System.Net;
using static Dapper.SqlMapper;
using static Service.Common_Service.Enum_TypeData;

namespace Service.Services
{
    public class AnalysisHeadAndGroup_Svr : IAnalysisHeadAndGroup_Svr
    {

        private readonly DB_Context _context;
        //private readonly IAppRead_WriteDbConn<ProductionPlantAndProductGroup_VM> AppRead_WriteDbConn;
        public IAccountsAnalysisGroup_Repo _AccountsAnalysisGroup_Repo;
        public IAccountsAnalysisHead_Repo _AccountsAnalysisHead_Repo;
        public IAccountsAnalysisHeadAssign_Repo _AccountsAnalysisHeadAssign_Repo;
        public IHeadIdExistsInVoucherDet_VMRepo _HeadIdExistsInVoucherDet_VMRepo;
        public IVoucherDetail_Repo _VoucherDetail_Repo;

        #region "Constructor"
        public AnalysisHeadAndGroup_Svr(DB_Context context)
        {
            _context = context;
            //AppRead_WriteDbConn = new AppRead_WriteDbConn<ProductionPlantAndProductGroup_VM>(context);

            _AccountsAnalysisGroup_Repo = new AccountsAnalysisGroup_Repo(context);
            _AccountsAnalysisHead_Repo = new AccountsAnalysisHead_Repo(context);
            _AccountsAnalysisHeadAssign_Repo = new AccountsAnalysisHeadAssign_Repo(context);
            _HeadIdExistsInVoucherDet_VMRepo = new HeadIdExistsInVoucherDet_VMRepo(context);
            _VoucherDetail_Repo = new VoucherDetail_Repo(context);
        }
        #endregion

        public IList<AccountsAnalysisGroup?> GetAllAnalysisGroups(AccountsAnalysisGroup? Entity)
        {
            return _AccountsAnalysisGroup_Repo.GetAnalysisGroups(Entity!);
        }

        public IList<AccountsAnalysisHead?> GetAnalysisHeadByGroupId(AccountsAnalysisHead? Entity)
        {
            return _AccountsAnalysisHead_Repo.GetRowsByGroupId(Entity!);
        }

        public IList<HeadIdExistsInVoucherDet_VM> CheckIfHeadExistsByGroup(HeadIdExistsInVoucherDet_VM? obj)
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
            return _HeadIdExistsInVoucherDet_VMRepo.GetRowsByGroupId(obj!)!;
        }

        //post
        public int? AddNewAnalysisGroup(AccountsAnalysisGroup? obj)
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
            var insertionAssurance = _AccountsAnalysisGroup_Repo.AddNewAnalysisGroup(obj!);
            return insertionAssurance!;
        }

        public int? AddNewAnalysisHead(AccountsAnalysisHead? obj)
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
            var insertionAssurance = _AccountsAnalysisHead_Repo.AddNewAnalysisHead(obj!);
            return insertionAssurance!;
        }

        public int? UpdateAnalysisHead(AccountsAnalysisHead? obj)
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();
            var updateAssurance = _AccountsAnalysisHead_Repo.UpdateAnalysisHead(obj!);
            return updateAssurance!;
        }


        public int? DeleteAnalysisGroup(AccountsAnalysisGroup? obj)
        {
            //return (IList<ProductionPlantAndProductGroup_VM>)_ProductionPlantAndProductGroup_VMR.AllProductionPlantAndProductGroup();
            //throw new NotImplementedException();


            AccountsAnalysisHead obj1 = new()
            {
                AnalysisGroupId = obj!.AnalysisGroupId,
            };
            AccountsAnalysisHeadAssignMOD obj2 = new()
            {
                AnalysisGroupId = obj!.AnalysisGroupId,
            };
            //delete all acc heads with that analysisGroupId first, from analysisHead table
            var deletationAssurance1 = _AccountsAnalysisHeadAssign_Repo.DeleteRowByJoinedId(obj2!);
            //delete all acc heads with that analysisGroupId first, from analysisHead table
            var deletationAssurance2 = _AccountsAnalysisHead_Repo.DeleteAnalysisHeadsByGroupId(obj1!);
            //then delete that analysisGroup from analysisGroup table
             var deletationAssurance3 = _AccountsAnalysisGroup_Repo.DeleteAnalysisGroup(obj!);
            return deletationAssurance3!;
        }

        public string? DeleteAnalysisHead(AccountsAnalysisHead? obj)
        {
            //check if the analysis head exists in voucher detail
            VoucherDetail obj1 = new()
            {
                AccountsAnalysis1 = (int?)obj!.AnalysisHeadId,
                AccountsAnalysis2 = (int?)obj.AnalysisHeadId,

            };
            var doesItExists = _VoucherDetail_Repo.RowsWithAnalysisId(obj1);
            string mssg;
            if (doesItExists.Count == 0)
            {
                var deletationAssurance = _AccountsAnalysisHead_Repo.DeleteAnalysisHeadById(obj!);
                if (deletationAssurance > 0)
                {
                    mssg = "successfullyDeleted";
                }
                else
                {
                    mssg = "Couldn't found any data to delete!";
                }

            }
            else
            {
                mssg = "exists";
            }

            //return
            return mssg;

        }
    }
}
