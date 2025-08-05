using CHECKER_MAKER_APP.BRIDGE;
using CHECKER_MAKER_APP.DbEngine;
using Microsoft.AspNetCore.Mvc;

namespace CHECKER_MAKER_APP.Controllers
{
    public class LogInController : Controller
    {

        private readonly ILogger<HomeController> _logger;
        private readonly CHECKER_MAKER_APP.DbEngine.DBEngine _DbEngine;

        public LogInController(ILogger<HomeController> logger,CHECKER_MAKER_APP.DbEngine.DBEngine  DbEngine)
        {
            _logger = logger;
            _DbEngine = DbEngine;
        }

        public IActionResult Index()
        {
            LogInModel LogInModelObj = new LogInModel();
            return View("LogIn",LogInModelObj);
        }

        public IActionResult LogInSubmit(LogInModel LogInModelObj)
        {
            try
            {
                if (LogInModelObj.UserName == "rohitjoijode" && LogInModelObj.Password == "admin@123")
                {
                    LogInModelObj.role = "maker";
                    ViewBag.IsSuccess = true;
                    return RedirectToAction("Maker", "Home");
                }
                else if (LogInModelObj.UserName == "amarjoijode" && LogInModelObj.Password == "admin@123")
                {
                    LogInModelObj.role = "checker";
                    ViewBag.IsSuccess = true;
                    return RedirectToAction("Checker","Home");
                }
                else
                {
                    ViewBag.IsSuccess = false;
                    ViewBag.Message = "Invalid UserName and Password";
                    return View("LogIn", LogInModelObj);
                }
                
            }
            catch (Exception ex)
            {
                ViewBag.IsSuccess = false;
                ViewBag.Message = "Something went wrong !!!";
            }
            return View("LogIn");
        }
    }
}
