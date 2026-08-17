using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class PaymentModeSetupAcceptor_VM
    {
        public virtual IList<PaymentModeSetup_VM>? PaymentModesToUpdate { get; set; }
    }
}
