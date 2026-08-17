using DAL.DBContext;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Dapper;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using Service.Common_Service.IServices;
using System.Data;
using System.Data.SqlClient;
using static NPOI.SS.Formula.PTG.ArrayPtg;
using static Service.Common_Service.Enum_TypeData;

namespace Service.Common_Service.Services
{
	public class AutoVoucher_Generater_Svr : IAutoVoucher_Generater_Svr
	{

		#region "Constructor"

		private readonly DB_Context _context;
		private readonly IAppRead_WriteDbConn<BiznessEvent> AppRead_WriteDbConn;
		private readonly IDbConnection Connection;
		public AutoVoucher_Generater_Svr(DB_Context context)
		{
			_context = context;
			AppRead_WriteDbConn = new AppRead_WriteDbConn<BiznessEvent>(_context);
			this.Connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString);

		}

		#endregion "End Constructor"

		#region "Variables"

		private string sqlQuery = "";
		private string _NoFormat = "";

		#endregion "Variables"




		private BiznessEventTypeDetail? BiznessEventTypeDetail_Obj = new();
		private BiznessEvent? BiznessEvent_Obj = new();
		private Company? Company_Obj = new();
		private Location? Location_Obj = new();
		private List<BiznessEventNoTag> BiznessEventNoTag_Objlist = new();
		//private BiznessEventNoTag? BiznessEventNoTag_Objlist = new();
		//private BiznessEventNoTag? BiznessEventNoTag_Objlists = new();  //rfdsfdsfsd
        private VoucherNo VoucherNo_ = new();



		public async Task<string> GenerateCodeByTagName(string eventName = null!, long eventTypeId = 0!, long companyId = 0, long locationId = 0, string userName = null!)
		{
			try
			{
				DateTime YearDate = DateTime.Now;

				
				string sql = @"SELECT top 1 * FROM Company where CompanyId =@CompanyId;
											SELECT top 1 * FROM Location where LocationId =@LocationId;
											SELECT  * FROM BiznessEventNoTag ;
                                            SELECT top 1 * FROM BiznessEventTypeDetail as betd
								                   left outer join BiznessEvent as be on be.BiznessEventId = betd.BiznessEventId
								                   where  be.Name = @Name and BiznessEventTypeId =@BiznessEventTypeId and LocationId = @LocationId and CompanyId = @CompanyId ;


											";

				using (var multi = await Connection.QueryMultipleAsync(sql, new { Name = eventName, BiznessEventTypeId = eventTypeId, CompanyId = companyId, LocationId = locationId }))
				{
					Company_Obj = await multi!.ReadFirstAsync<Company>();
					Location_Obj = await multi.ReadFirstAsync<Location>();	
					BiznessEventNoTag_Objlist = multi.Read<BiznessEventNoTag>().ToList();

                    BiznessEventTypeDetail_Obj = await multi.ReadFirstAsync<BiznessEventTypeDetail>();
					//BiznessEventNoTag_Objlist = await multi!.ReadFirstAsync<BiznessEventNoTag>();

					//BiznessEventNoTag_Objlists = multi.Read<BiznessEventNoTag>().ToList()!;  // saiful

				}


                if (BiznessEventTypeDetail_Obj != null)
				{

					if (BiznessEventTypeDetail_Obj.EventNoFormat != null)
					{

						if ("Y" == Company_Obj!.FinancialYear && "SC" == BiznessEventTypeDetail_Obj.EventInitial && YearDate.Month > 6)
						{
							YearDate = YearDate.AddYears(1);
						}


						string[] eventFormat = BiznessEventTypeDetail_Obj.EventNoFormat!.Split('#');

						for (int i = 0; i < eventFormat.Length - 1; i++)
						{
							BiznessEventNoTag? BiznessEventNoTag_Obj = BiznessEventNoTag_Objlist.Where(x => x.BiznessEventNoTagId == long.Parse(eventFormat[i])).FirstOrDefault();
							if (BiznessEventNoTag_Obj != null)
							{
								_NoFormat += BiznessEventNoTag_Obj.TagShortName!.Trim().Equals("COMPANY") ? Company_Obj.Code : "";
								_NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("LOCATION") ? Location_Obj!.Code : "";

								_NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("INITIAL") ? eventName == AUTO_ID_FOR.Event.ToString() ? BiznessEventTypeDetail_Obj.EventInitial : BiznessEventTypeDetail_Obj.VoucherInitial : "";
								_NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("-") || BiznessEventNoTag_Obj.TagShortName.Trim().Equals("/") ? BiznessEventNoTag_Obj.TagShortName.Trim() : "";
								_NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("USER") ? userName : "";
								_NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("YEAR(4)") ? YearDate.ToString("yyyy") : "";
								_NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("MONTH(2)") ? DateTime.Now.ToString("MM") : "";
								_NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("YEAR(2)") ? YearDate.ToString("yy") : "";
								_NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("S.PERSON") ? userName : "";
							}
						}
					}
					else
					{
						_NoFormat = "Missing Event No Formate";
					}

				}
				else
				{
					_NoFormat = "Missing Event Setup on Biznessevent Type Detail Table with " + eventName;
				}


				return _NoFormat;
			}
			catch (Exception)
			{
				return null!;
			}

		}
		public async Task<VoucherNo> GenerateVoucherSerial(string eventName = null!, long eventTypeId = 0!, long companyId = 0, long locationId = 0, string userName = null!)
		{

			try
			{
				VoucherNo_ = new();

				sqlQuery = @"SELECT top(1) VoucherNoId, VoucherNo as VoucherNo1, Year, Initial, vno.LocationId, vno.CompanyId
										 FROM VoucherNo as vno
										 left outer join BiznessEventTypeDetail  betd on betd.EventInitial=vno.Initial and betd.LocationId = vno.LocationId and betd.CompanyId = vno.CompanyId 
										 left outer join BiznessEvent   be on be.BiznessEventId=betd.BiznessEventId
										   where  be.Name = @Name
												and vno.Year = @Year
												and betd.BiznessEventTypeId =@BiznessEventTypeId 
												and betd.LocationId = @LocationId 
												and betd.CompanyId = @CompanyId
										 
										  ;";

				VoucherNo_ = Connection.Query<VoucherNo>(sqlQuery, new { Name = eventName, Year = DateTime.Now.ToString("yyyy"), BiznessEventTypeId = eventTypeId, LocationId = locationId, CompanyId = companyId }).FirstOrDefault()!;

				if (VoucherNo_ == null)
				{
					VoucherNo_ = new();
					VoucherNo_!.VoucherNo1 = await GenerateCodeByTagName(eventName, eventTypeId, companyId, locationId, userName) + "000001";
					VoucherNo_.Year = DateTime.Now.ToString("yyyy");
					VoucherNo_.Initial = BiznessEventTypeDetail_Obj!.VoucherInitial!;
					VoucherNo_.LocationId = locationId;
					VoucherNo_.CompanyId = companyId;

				}
				///VoucherNo_!.VoucherNo1 = await GenerateCodeByTagName(eventName, eventTypeId, companyId, locationId, userName) + "000001";

				return VoucherNo_!;

			}
			catch (Exception)
			{
				return null!;
			}



		}

		public async Task<VoucherNo> GetVoucerNoAsync(string eventName = null!, long eventTypeId = 0!, long companyId = 0, long locationId = 0, string userName = null!)
		{
			VoucherNo_ = new();

			VoucherNo_ = await GenerateVoucherSerial(eventName, eventTypeId, companyId, locationId, userName);

			if (VoucherNo_!.VoucherNoId != 0 && VoucherNo_!.VoucherNo1 != null)
			{
				var Last_VoucherNo = VoucherNo_.VoucherNo1!.Split('-').Last();
				VoucherNo_.VoucherNo1 = (VoucherNo_.VoucherNo1!.Remove(VoucherNo_.VoucherNo1!.Length - Last_VoucherNo.Length)) + (Convert.ToInt32(Last_VoucherNo) + 1).ToString("D6");

			}

			return VoucherNo_;
		}



		//public async Task<VoucherNo> GenerateVoucherSerial(string eventName = null!, long eventTypeId = 0!, long companyId = 0, long locationId = 0, string userName = null!)
		//{

		//	try
		//	{
		//		VoucherNo_ = new();



		//		sqlQuery = @"SELECT top 1 * FROM BiznessEvent where Name =@Name;";

		//		BiznessEvent_Obj = Connection.Query<BiznessEvent>(sqlQuery, new { Name = eventName }).FirstOrDefault();

		//		//BiznessEvent_Obj = AppRead_WriteDbConn.Query(sqlQuery, new { Name = eventName }).AsEnumerable().FirstOrDefault();

		//		//BiznessEvent_Obj = _context.BiznessEvents.Where(w => w.Name == eventName).AsEnumerable().FirstOrDefault();

		//		if (BiznessEvent_Obj != null)
		//		{


		//			sqlQuery = @"SELECT top 1 * FROM BiznessEventTypeDetail where BiznessEventId = @BiznessEventId and BiznessEventTypeId =@BiznessEventTypeId and LocationId = @LocationId and CompanyId = @CompanyId ;";

		//			BiznessEventTypeDetail_Obj = Connection.Query<BiznessEventTypeDetail>(sqlQuery, new { BiznessEventId = BiznessEvent_Obj.BiznessEventId, BiznessEventTypeId = eventTypeId, LocationId = locationId, CompanyId = companyId }).FirstOrDefault();

		//			//BiznessEventTypeDetail_Obj = _context.BiznessEventTypeDetails.Where(w => w.BiznessEventId == BiznessEvent_Obj.BiznessEventId && w.LocationId == locationId && w.CompanyId == companyId).AsEnumerable().FirstOrDefault();

		//			if (BiznessEventTypeDetail_Obj != null)
		//			{
		//				if (BiznessEventTypeDetail_Obj.EventInitial != null)
		//				{
		//					DateTime aDate = DateTime.Now;



		//					sqlQuery = @"SELECT top 1 VoucherNoId, VoucherNo as VoucherNo1, Year, Initial, LocationId, CompanyId
		//                                              FROM VoucherNo where Year = @Year and Initial =@Initial and LocationId = @LocationId and CompanyId = @CompanyId ;";
		//					VoucherNo_ = Connection.Query<VoucherNo>(sqlQuery, new { Year = aDate.ToString("yyyy"), Initial = BiznessEventTypeDetail_Obj.EventInitial, LocationId = locationId, CompanyId = companyId }).FirstOrDefault()!;

		//					//VoucherNo_ = _context.VoucherNos.Where(w => w.Year == aDate.ToString("yyyy") && w.Initial == BiznessEventTypeDetail_Obj.EventInitial && w.LocationId == locationId && w.CompanyId == companyId).AsEnumerable().FirstOrDefault()!;

		//					if (VoucherNo_ == null)
		//					{
		//						VoucherNo_ = new();
		//						VoucherNo_!.VoucherNo1 = await GenerateCodeByTagName(eventName, eventTypeId, companyId, locationId, userName) + "000001";
		//						VoucherNo_.Year = aDate.ToString("yyyy");
		//						VoucherNo_.Initial = BiznessEventTypeDetail_Obj!.VoucherInitial!;
		//						VoucherNo_.LocationId = 1;
		//						VoucherNo_.CompanyId = 1;


		//						// int _VoucherNo = (int)_VoucherNo_Repo.VoucherNo_Insert<VoucherNo>(Entty.VoucherNo)!;

		//					}
		//				}
		//			}
		//		}
		//		return VoucherNo_!;

		//	}
		//	catch (Exception)
		//	{
		//		return null!;
		//	}



		//}



		//public Task<string> GenerateCode_CallTypeWise(string eventName, long eventTypeId, long companyId, long locationId, string userName, string eventname, string CallType)
		//{

		//    sqlQuery = @"SELECT top 1 * FROM BiznessEvent where Name =@Name;";

		//    BiznessEvent_Model? BiznessEvent_Obj = d_conn.GetData_ObjList<BiznessEvent_Model>(sqlQuery, new { Name = eventName }).FirstOrDefault();


		//    BiznessEventTypeDetail_Model? BiznessEventTypeDetail_Obj = new();
		//    string _NoFormat = "";

		//    if (BiznessEvent_Obj != null)
		//    {
		//        sqlQuery = @"SELECT top 1 * FROM BiznessEventTypeDetail where BiznessEventId = @BiznessEventId and BiznessEventTypeId =@BiznessEventTypeId and LocationId = @LocationId and CompanyId = @CompanyId ;";
		//        BiznessEventTypeDetail_Obj = d_conn.GetData_ObjList<BiznessEventTypeDetail_Model>(sqlQuery, new { BiznessEvent_Obj.BiznessEventId, BiznessEventTypeId = eventTypeId, LocationId = locationId, CompanyId = companyId }).FirstOrDefault();

		//    }
		//    else
		//        _NoFormat = "Missing Event Setup";

		//    if (BiznessEventTypeDetail_Obj == null)
		//        _NoFormat = "Missing Event Setup on BiznesseventTypeDetail Table with " + eventName;
		//    else
		//    {
		//        if (BiznessEventTypeDetail_Obj.EventNoFormat == null)
		//            _NoFormat = "Missing Event No Formate";
		//        else
		//        {

		//            sqlQuery = @"SELECT top 1 * FROM Company where CompanyId =@CompanyId;";
		//            Company_Model? Company_Obj = d_conn.GetData_ObjList<Company_Model>(sqlQuery, new { CompanyId = companyId }).FirstOrDefault();

		//            sqlQuery = @"SELECT top 1 * FROM Location where LocationId =@LocationId;";
		//            Location_Model? Location_Obj = d_conn.GetData_ObjList<Location_Model>(sqlQuery, new { LocationId = locationId }).FirstOrDefault();


		//            string[] eventFormat = BiznessEventTypeDetail_Obj.EventNoFormat.Split('#');
		//            DateTime YearDate = DateTime.Now;

		//            if ("Y" == Company_Obj!.FinancialYear && "SC" == BiznessEventTypeDetail_Obj.EventInitial && YearDate.Month > 6)
		//            {
		//                YearDate = YearDate.AddYears(1);
		//            }

		//            sqlQuery = @"SELECT * FROM BiznessEventNoTag ;";
		//            List<BiznessEventNoTag> BiznessEventNoTag_Objlist = d_conn.GetData_ObjList<BiznessEventNoTag>(sqlQuery);


		//            for (int i = 0; i < eventFormat.Length - 1; i++)
		//            {
		//                BiznessEventNoTag? BiznessEventNoTag_Obj = BiznessEventNoTag_Objlist.Where(x => x.BiznessEventNoTagId == long.Parse(eventFormat[i])).FirstOrDefault();
		//                if (BiznessEventNoTag_Obj != null)
		//                {

		//                    if (eventName == Bizness_Event.ServiceCall.ToString())
		//                    {
		//                        Company_Obj.Code = CallType;
		//                        Location_Obj!.Code = "";
		//                    }

		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName!.Trim().Equals("COMPANY") ? Company_Obj.Code : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("LOCATION") ? Location_Obj!.Code : "";


		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("INITIAL") ? eventname == AUTO_ID_FOR.Event.ToString() ? BiznessEventTypeDetail_Obj.EventInitial : BiznessEventTypeDetail_Obj.VoucherInitial : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("-") || BiznessEventNoTag_Obj.TagShortName.Trim().Equals("/") ? BiznessEventNoTag_Obj.TagShortName.Trim() : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("USER") ? userName : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("YEAR(4)") ? YearDate.ToString("yyyy") : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("MONTH(2)") ? DateTime.Now.ToString("MM") : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("YEAR(2)") ? YearDate.ToString("yy") : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("S.PERSON") ? userName : "";
		//                }
		//            }
		//        }
		//    }
		//    return Task.FromResult(_NoFormat);
		//}




		//public Result GenerateNewCodeByTagName(string eventName, long eventTypeId, long companyId, long locationId, string userName, string eventname)
		//{
		//    Result _Result = new Result();
		//    List<BiznessEventNoTag> BiznessEventNoTag_Objlist = _CommonService.SelectBiznessEventNoTag(new BiznessEventNoTag());
		//    BiznessEvent BiznessEvent_Obj = _CommonService.SelectBiznessEvent(new BiznessEvent { Name = eventName }).FirstOrDefault();
		//    ComBiznessEventFNoGen _ComBiznessEventFNoGen = new ComBiznessEventFNoGen();
		//    BiznessEventDetail BiznessEvent_ObjDetail = new BiznessEventDetail();
		//    BiznessEventTypeDetail BiznessEventTypeDetail_Obj = new BiznessEventTypeDetail();
		//    string _NoFormat = "";
		//    bool isFormat = false;
		//    if (BiznessEvent_Obj != null)
		//    {
		//        BiznessEvent_ObjDetail = _CommonService.SelectBiznessEventDetailOnly(new BiznessEventDetail { BiznessEventId = BiznessEvent_Obj.BiznessEventId, LocationId = locationId, CompanyId = companyId }).FirstOrDefault();
		//        if (BiznessEvent_ObjDetail == null)
		//        {
		//            BiznessEventTypeDetail_Obj = _CommonService.SelectBiznessEventTypeDetail(new BiznessEventTypeDetail { BiznessEventId = BiznessEvent_Obj.BiznessEventId, BiznessEventTypeId = eventTypeId, LocationId = locationId, CompanyId = companyId }).FirstOrDefault();
		//            if (BiznessEventTypeDetail_Obj == null)
		//            {
		//                _Result.IsSuccess = false;
		//                _NoFormat = "Missing Event Setup on BiznesseventDetail Table with " + eventName;
		//            }
		//            else
		//            {
		//                if (BiznessEventTypeDetail_Obj.EventNoFormat == null)
		//                {
		//                    _Result.IsSuccess = false;
		//                    _NoFormat = "Missing Event No Formate";
		//                }
		//                else
		//                {
		//                    isFormat = true;
		//                    _ComBiznessEventFNoGen.EventNoFormat = BiznessEventTypeDetail_Obj.EventNoFormat;
		//                    _ComBiznessEventFNoGen.EventInitial = BiznessEventTypeDetail_Obj.EventInitial;
		//                    _ComBiznessEventFNoGen.VoucherInitial = BiznessEventTypeDetail_Obj.VoucherInitial;
		//                }
		//            }
		//        }
		//        else
		//        {
		//            if (BiznessEvent_ObjDetail.EventNoFormat == null)
		//            {
		//                _Result.IsSuccess = false;
		//                _NoFormat = "Missing Event No Formate";
		//            }
		//            else
		//            {
		//                isFormat = true;
		//                _ComBiznessEventFNoGen.EventNoFormat = BiznessEvent_ObjDetail.EventNoFormat;
		//                _ComBiznessEventFNoGen.EventInitial = BiznessEvent_ObjDetail.EventInitial;
		//                _ComBiznessEventFNoGen.VoucherInitial = BiznessEvent_ObjDetail.VoucherInitial;
		//            }
		//        }
		//        if (isFormat)
		//        {
		//            _Result.IsSuccess = true;
		//            Company Company_Obj = _CommonService.SelectCompany(new Company { CompanyId = companyId }).FirstOrDefault();
		//            Location aLocation = _CommonService.SelectLocationOnly(new Location { LocationId = locationId }).FirstOrDefault();
		//            string[] eventFormat = _ComBiznessEventFNoGen.EventNoFormat.Split('#');
		//            for (int i = 0; i < (eventFormat.Length - 1); i++)
		//            {
		//                BiznessEventNoTag BiznessEventNoTag_Obj = BiznessEventNoTag_Objlist.Where(x => x.BiznessEventNoTagId == long.Parse(eventFormat[i])).FirstOrDefault();
		//                if (BiznessEventNoTag_Obj != null)
		//                {
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("COMPANY") ? Company_Obj.Code : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("LOCATION") ? aLocation.Code : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("INITIAL") ?
		//                        (eventname == AUTO_ID_FOR.Event.ToString() ? _ComBiznessEventFNoGen.EventInitial : _ComBiznessEventFNoGen.VoucherInitial) : "";
		//                    _NoFormat += (BiznessEventNoTag_Obj.TagShortName.Trim().Equals("-") || BiznessEventNoTag_Obj.TagShortName.Trim().Equals("/")) ? BiznessEventNoTag_Obj.TagShortName.Trim() : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("USER") ? userName : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("YEAR(4)") ? DateTime.Now.ToString("yyyy") : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("MONTH(2)") ? DateTime.Now.ToString("MM") : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("YEAR(2)") ? DateTime.Now.ToString("yy") : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("S.PERSON") ? userName : "";
		//                }
		//            }
		//        }
		//    }
		//    else
		//    {
		//        _Result.IsSuccess = false;
		//        _NoFormat = "Missing Event Setup";
		//    }
		//    _Result.Message = _NoFormat;
		//    _Result.BiznessEventTypeDetail_EventInitial = _ComBiznessEventFNoGen.EventInitial;
		//    _Result.BiznessEventTypeDetail_VoucherInitial = _ComBiznessEventFNoGen.VoucherInitial;
		//    return _Result;
		//}

		//public Result GenerateNewCodeByTagName_VAT(string eventName, long eventTypeId, long companyId, long locationId, string userName, string eventname)
		//{
		//    Result _Result = new Result();
		//    List<BiznessEventNoTag> BiznessEventNoTag_Objlist = _CommonService.SelectBiznessEventNoTag(new BiznessEventNoTag());
		//    BiznessEvent BiznessEvent_Obj = _CommonService.SelectBiznessEvent(new BiznessEvent { Name = eventName }).FirstOrDefault();
		//    ComBiznessEventFNoGen _ComBiznessEventFNoGen = new ComBiznessEventFNoGen();
		//    BiznessEventDetail BiznessEvent_ObjDetail = new BiznessEventDetail();
		//    BiznessEventTypeDetail BiznessEventTypeDetail_Obj = new BiznessEventTypeDetail();
		//    string _NoFormat = "";
		//    bool isFormat = false;
		//    if (BiznessEvent_Obj != null)
		//    {
		//        BiznessEvent_ObjDetail = _CommonService.SelectBiznessEventDetailOnly(new BiznessEventDetail { BiznessEventId = BiznessEvent_Obj.BiznessEventId, LocationId = locationId, CompanyId = companyId }).FirstOrDefault();
		//        if (BiznessEvent_ObjDetail == null)
		//        {
		//            BiznessEventTypeDetail_Obj = _CommonService.SelectBiznessEventTypeDetail(new BiznessEventTypeDetail { BiznessEventId = BiznessEvent_Obj.BiznessEventId, BiznessEventTypeId = eventTypeId, LocationId = locationId, CompanyId = companyId }).FirstOrDefault();
		//            if (BiznessEventTypeDetail_Obj == null)
		//            {
		//                _Result.IsSuccess = false;
		//                _NoFormat = "Missing Event Setup on BiznesseventDetail Table with " + eventName;
		//            }
		//            else
		//            {
		//                if (BiznessEventTypeDetail_Obj.EventNoFormat == null)
		//                {
		//                    _Result.IsSuccess = false;
		//                    _NoFormat = "Missing Event No Formate";
		//                }
		//                else
		//                {
		//                    isFormat = true;
		//                    _ComBiznessEventFNoGen.EventNoFormat = BiznessEventTypeDetail_Obj.EventNoFormat;
		//                    _ComBiznessEventFNoGen.EventInitial = BiznessEventTypeDetail_Obj.EventInitial;
		//                    _ComBiznessEventFNoGen.VoucherInitial = BiznessEventTypeDetail_Obj.VoucherInitial;
		//                }
		//            }
		//        }
		//        else
		//        {
		//            if (BiznessEvent_ObjDetail.EventNoFormat == null)
		//            {
		//                _Result.IsSuccess = false;
		//                _NoFormat = "Missing Event No Formate";
		//            }
		//            else
		//            {
		//                isFormat = true;
		//                _ComBiznessEventFNoGen.EventNoFormat = BiznessEvent_ObjDetail.EventNoFormat;
		//                _ComBiznessEventFNoGen.EventInitial = BiznessEvent_ObjDetail.EventInitial;
		//                _ComBiznessEventFNoGen.VoucherInitial = BiznessEvent_ObjDetail.VoucherInitial;
		//            }
		//        }
		//        if (isFormat)
		//        {
		//            _Result.IsSuccess = true;
		//            Company Company_Obj = _CommonService.SelectCompany(new Company { CompanyId = companyId }).FirstOrDefault();
		//            Location aLocation = _CommonService.SelectLocationOnly(new Location { LocationId = locationId }).FirstOrDefault();
		//            string[] eventFormat = _ComBiznessEventFNoGen.EventNoFormat.Split('#');
		//            for (int i = 0; i < (eventFormat.Length - 1); i++)
		//            {
		//                BiznessEventNoTag BiznessEventNoTag_Obj = BiznessEventNoTag_Objlist.Where(x => x.BiznessEventNoTagId == long.Parse(eventFormat[i])).FirstOrDefault();
		//                if (BiznessEventNoTag_Obj != null)
		//                {
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("COMPANY") ? Company_Obj.Code : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("LOCATION") ? aLocation.Code : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("INITIAL") ?
		//                        (eventname == AUTO_ID_FOR.Event.ToString() ? _ComBiznessEventFNoGen.EventInitial : _ComBiznessEventFNoGen.VoucherInitial) : "";
		//                    _NoFormat += (BiznessEventNoTag_Obj.TagShortName.Trim().Equals("-") || BiznessEventNoTag_Obj.TagShortName.Trim().Equals("/")) ? BiznessEventNoTag_Obj.TagShortName.Trim() : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("USER") ? userName : "";
		//                    //_NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("YEAR(4)") ? DateTime.Now.ToString("yyyy") : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("YEAR(4)") ? GetYearForTag() : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("MONTH(2)") ? DateTime.Now.ToString("MM") : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("YEAR(2)") ? DateTime.Now.ToString("yy") : "";
		//                    _NoFormat += BiznessEventNoTag_Obj.TagShortName.Trim().Equals("S.PERSON") ? userName : "";
		//                }
		//            }
		//        }
		//    }
		//    else
		//    {
		//        _Result.IsSuccess = false;
		//        _NoFormat = "Missing Event Setup";
		//    }
		//    _Result.Message = _NoFormat;
		//    _Result.BiznessEventTypeDetail_EventInitial = _ComBiznessEventFNoGen.EventInitial;
		//    _Result.BiznessEventTypeDetail_VoucherInitial = _ComBiznessEventFNoGen.VoucherInitial;
		//    return _Result;
		//}

		private string GetYearForTag()
		{
			string res = "";
			int CurrentMonth = DateTime.Now.Month;
			int CurrentYear = DateTime.Now.Year;
			if (CurrentMonth < 7)
			{
				int prevYr = CurrentYear - 1;
				res += prevYr + "-" + DateTime.Now.ToString("yy");
			}
			else
			{
				int nxtYr = CurrentYear + 1;
				DateTime NxtYear = new(nxtYr, 1, 1);
				res += DateTime.Now.ToString("yyyy") + "-" + NxtYear.ToString("yy");
			}
			return res;
		}
	}
}
