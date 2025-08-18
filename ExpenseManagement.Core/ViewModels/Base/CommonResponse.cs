using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Core.ViewModels.Base
{
    public class CommonResponse<T>
    {
        public CommonResponse() { }

        public CommonResponse(string code,string status,string message, T data=default, List<Error> errors=null)
        {
            Code = code;
            Status = status;
            Message = message;
            Data = data;
            Errors = errors;
        }
        public string Code { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public T Data { get; set; } 
        public List<Error> Errors { get; set; } 
        
        public class Error
        { 
            public string Field { get; set; }
            public string Message { get; set; }    
        }
        
    }
}
