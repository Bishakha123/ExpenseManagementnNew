using ExpenseManagement.Core.Helpers.DataHelpers;
using ExpenseManagement.Core.ViewModels.Base;
using ExpenseManagement.Core.ViewModels.Expenses;
using ExpenseManagement.Data.Repositories.ProcedureCalls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExpenseManagement.Core.Helpers.DataHelpers.DataTableHelper;
using ExpenseManagement.Data.ProcedureModels;


namespace ExpenseManagement.Services.Expenses
{
    public class ExpenseService : IExpenseService
    {
        DbAccess con = new DbAccess();
        public CommonResponse<DTResult<ExpenseModel>> SearchExpense(ExpenseParameters helper)
        {
            DTResult<ExpenseModel> response = new DTResult<ExpenseModel>();
            try
            {
                ProcExpense ProcExpense = new ProcExpense()
                {
                    Flag = "select",
                    ActionUser = "",//_unitOfWork.ActionUser.Mobile,
                    ExpenseId = helper.ExpenseId,
                    ExpenseTypeId = helper.ExpenseTypeId,
                    Amount = helper.Amount,
                    BankId = helper.BankId,
                    ExpenseName = helper.ExpenseName,
                    OrderBy = helper.SortOrder,
                    Skip = helper.Start,
                    Draw = helper.Draw,
                }; 
                var result = con.selectProcExpense(ProcExpense);
                response.RecordsFiltered = result.TotalRecord;
                response.RecordsTotal = result.TotalRecord;
                response.Draw = helper.Draw;


                response.Data = new List<ExpenseModel>();
                if (response.RecordsFiltered > 0)
                {
                    response.Data = result.Data.Select(x => new ExpenseModel()
                    {
                        RowId = x.RowId,
                        ExpenseId = x.ExpenseId,
                        ExpenseTypeId = x.ExpenseTypeId,
                        Amount = x.Amount,
                        BankId = x.BankId,
                        ExpenseName = string.IsNullOrEmpty(x.ExpenseName) ? "" : x.ExpenseName.ToString(),
                        UpdatedBy = x.UpdatedBy,
                        UpdatedDate = x.UpdatedDate
                    }).ToList();
                }
                return new CommonResponse<DTResult<ExpenseModel>>("000", "Success", "", response); 
            }
            catch (Exception ex)
            {
                return new CommonResponse<DTResult<ExpenseModel>>("500", "Failed", "Error Occured: " + ex.Message);
            }
        }
    }
    public interface IExpenseService
    {
        CommonResponse<DTResult<ExpenseModel>> SearchExpense(ExpenseParameters helper);
    }

}
