using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExpenseManagement.Core.Helpers.DataHelpers.DataTableHelper;

namespace ExpenseManagement.Core.Helpers.DataHelpers
{ 
    public class ExpenseParameters : DTParameters
    {
        public long? ExpenseId { get; set; }
        public int? ExpenseTypeId { get; set; }
        public decimal? Amount { get; set; }
        public int? BankId { get; set; }
        public string ExpenseName { get; set; }

    }
}
