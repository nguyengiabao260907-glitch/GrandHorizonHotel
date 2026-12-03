using System.Web.Mvc;
using LapTrinhWeb_pro.Models;

namespace LapTrinhWeb_pro.Controllers
{
    public class ServicesController : Controller
    {
        
        
        
        public ActionResult Index()
        {
            return View(ServiceCatalog.All);
        }
    }
}
