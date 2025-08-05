using CHECKER_MAKER_APP.BAL;
using CHECKER_MAKER_APP.BRIDGE;
using CHECKER_MAKER_APP.DAL;
using CHECKER_MAKER_APP.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CHECKER_MAKER_APP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CHECKER_MAKER_APP.DbEngine.DBEngine _DbEngine;
        private readonly IRepo _IRepo;
        

        public HomeController(ILogger<HomeController> logger,IRepo IRepo, CHECKER_MAKER_APP.DbEngine.DBEngine DbEngine)
        {
            _logger = logger;
            _DbEngine = DbEngine;
            _IRepo = IRepo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Maker()
        {
            CHECKER_MAKER_APP.DAL.MakerInfo MakerInfoObj = new CHECKER_MAKER_APP.DAL.MakerInfo();
            var MakerInfosObj = _DbEngine.MakerInfo.ToList();
            return View(MakerInfosObj);
        }


        public IActionResult AddMakerPage()
        {
             return View();
        }

        public IActionResult EditMakerPage(string Id)
        {
            int id = Convert.ToInt32(Id);
            CHECKER_MAKER_APP.DAL.MakerInfo MakerInfoObj = _DbEngine.MakerInfo.FirstOrDefault(x => x.id == id);
            return View("EditMaker",MakerInfoObj);
        }

        public IActionResult EditMaker(CHECKER_MAKER_APP.BRIDGE.MakerInfo MakerInfoObj)
        {
            Response response = new Response();
            response = _IRepo.EditMakersData(MakerInfoObj);

            if (response.IsSuccess == true)
            {
                return RedirectToAction("Maker", "Home");
            }
            else
            {
                return RedirectToAction("AddMakerPage", "Home");
            }
        }

        public IActionResult SubmitMaker(CHECKER_MAKER_APP.BRIDGE.MakerInfo MakerInfoObj)
        {
            Response response = new Response();
            response = _IRepo.SaveMakersData(MakerInfoObj);

            if (response.IsSuccess == true)
            {
                return RedirectToAction("Maker","Home");
            }else
            {
                return RedirectToAction("AddMakerPage","Home");
            }
        }

        public IActionResult DeleteMaker(string Id)
        {
            Response response = new Response();
            response = _IRepo.DeleteMakersData(Id);

            if (response.IsSuccess == true)
            {
                return RedirectToAction("Maker", "Home");
            }
            else
            {
                return RedirectToAction("AddMakerPage", "Home");
            }
        }







        public IActionResult Checker()
        {
            CHECKER_MAKER_APP.DAL.MakerInfo MakerInfoObj = new CHECKER_MAKER_APP.DAL.MakerInfo();
            var MakerInfosObj = _DbEngine.MakerInfo.ToList();
            return View(MakerInfosObj);
        }

        public IActionResult ApprovedChecker(string Id)
        {
            Response response = new Response();
            response = _IRepo.CheckerApproved(Id);

            if (response.IsSuccess == true)
            {
                return RedirectToAction("Checker","Home");
            }
            else
            {
                return RedirectToAction("Checker", "Home");
            }


        }

        

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
