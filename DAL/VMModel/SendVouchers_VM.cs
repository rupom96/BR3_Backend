using DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DAL.VMModel
{
    public class SendVouchers_VM
    {
        [BindProperty]
        public virtual IList<Voucher>? Voucher { get; set; }
        [BindProperty]
        public virtual SecurityUser? UserInfos { get; set; }
    }
}
