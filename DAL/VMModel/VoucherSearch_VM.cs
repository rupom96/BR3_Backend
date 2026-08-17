
using DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace DAL.VMModel
{
    public class VoucherSearch_VM
    {
        [BindProperty]
        public virtual DateTime? DateTo { get; set; }
        public virtual DateTime? DateFrom { get; set; }
        public virtual string? VoucherNo { get; set; }
        public virtual Guid? VoucherId { get; set; }
        public virtual string? VoucherType { get; set; } //jv na dv, na cv oi type

        public virtual long? LocationId { get; set; }
        public virtual long? CompanyId { get; set; }
        public virtual string? CollectionModeName { get; set; }
        public virtual int? CollectionModeId { get; set; }
        public virtual string? SubCollectionModeName { get; set; }
        public virtual int? SubCollectionModeId { get; set; }
        public virtual string? AuthorizationNo { get; set; }


    }
}
