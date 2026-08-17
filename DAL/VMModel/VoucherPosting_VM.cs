using DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DAL.VMModel
{
    public class VoucherPosting_VM
    {

        public Guid VoucherId { get; set; }
        public string? VoucherNo { get; set; } = null!;
        public long? LocationId { get; set; }
        public string? LocationName { get; set; }
        public DateTime VoucherDateTime { get; set; }
        public string? VoucherDate { get; set; }
        public string? VoucherTime { get; set; }

        public string? VoucherType { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public double? Amount { get; set; }
        public string? PreparedBy { get; set; }


    }
}
