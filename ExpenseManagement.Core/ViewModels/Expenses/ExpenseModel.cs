using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Core.ViewModels.Expenses
{
    public class ExpenseModel
    {
        public int? RowId { get; set; }
        public long? ExpenseId { get; set; } 
        public int? ExpenseTypeId { get; set; }   
        public decimal? Amount { get; set; }    
        public int? BankId { get; set; }
        public string ExpenseName { get; set; }

        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime?  UpdatedDate    { get; set; }
    }
}
