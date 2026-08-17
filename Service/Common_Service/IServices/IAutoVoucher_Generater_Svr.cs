
using DAL.Models;

namespace Service.Common_Service.IServices
{
    public interface IAutoVoucher_Generater_Svr
    {
        public Task<string> GenerateCodeByTagName(string eventName = null!, long eventTypeId = 0!, long companyId = 0, long locationId = 0, string userName = null!);

        Task<VoucherNo> GenerateVoucherSerial(string eventName = null!, long eventTypeId = 0!, long companyId = 0, long locationId = 0, string userName = null!);
        Task<VoucherNo> GetVoucerNoAsync(string eventName = null!, long eventTypeId = 0!, long companyId = 0, long locationId = 0, string userName = null!);


	}
}
