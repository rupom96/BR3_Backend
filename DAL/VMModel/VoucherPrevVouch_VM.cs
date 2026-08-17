using DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class VoucherPrevVouch_VM
    {

        public Guid VoucherId { get; set; }
        public string? VoucherNo { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string? BuyerName { get; set; } = null!;
        public string? BuyerPhone { get; set; }

        public string? CollectionMode { get; set; }

        ////////////New on below line///////
        //public string? CollectionModeName { get; set; }
        public long? CollectionModeId { get; set; }


        public string? SubCollectionMode { get; set; }

        public long? SubCollectionModeId { get; set; }

        public double? CollectedAmount { get; set; }
        public string? Remarks { get; set; }

        public string? Location { get; set; }

        ///////////////New////////////////////////
      
        public double? Debit { get; set; }
        public double? Credit { get; set; }

        public long? ExistingHeadId { get; set; }
        public string? ExistingHeadName { get; set; }
        public string? ExistingParticulars { get; set; }

        public long? CounterHeadId { get; set; }
        public string? CounterHeadName { get; set; }
        public string? CounterParticulars { get; set; }

        public double? Amount { get; set; }

        public string? AuthorizationNo { get; set; }

        public long? LocationId { get; set; }
        public string? LocationName { get; set; }

        public string? ReferenceNo { get; set; }
        public long? ProjectId { get; set; }


    }
}

