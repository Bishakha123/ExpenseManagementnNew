using Microsoft.AspNetCore.Mvc;

namespace ExpenseManagement.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ExpenseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
