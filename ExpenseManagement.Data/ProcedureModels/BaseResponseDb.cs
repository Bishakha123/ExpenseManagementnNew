using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Data.ProcedureModels
{
    public class BaseResponseDb
    {
       
    }
    public class BaseResponseWithCount<T>
    {
        public int TotalRecord {  get; set; }
        public int FilterRecord {  get; set; }
        public T Data { get; set; }
    }
}
