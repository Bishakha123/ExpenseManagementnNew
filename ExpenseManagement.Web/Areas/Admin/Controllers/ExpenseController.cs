using ExpenseManagement.Core.Helpers.DataHelpers;
using ExpenseManagement.Services.Expenses;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseManagement.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ExpenseController : Controller
    {
        private readonly IExpenseService _expenseService;

        public ExpenseController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DataHandler([FromBody] ExpenseParameters helper)
        {
            return Ok(_expenseService.SearchExpense(helper).Data);
        }
    }
}


