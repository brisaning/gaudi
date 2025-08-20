using Microsoft.AspNet.Identity;
using SNS.AUD.BLL.Adapters;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    public class HomeController : MasterController
    {
        public ActionResult Index()
        {
            if (Request.IsAuthenticated)
                return View("UserIndex");
            return View();
        }

        [Authorize]
        [HttpGet]
        public ActionResult Menu(Guid id)
        {
            return PartialView("_Menu", MenuAd.Instance.GetByUserId(id, User.Identity.GetUserId()));
        }

        [Authorize]
        [HttpGet]
        public ActionResult Plantillas()
        {
            return PartialView();
        }

        public async Task<ActionResult> PlantillasGrid()
        {
            return PartialView("_PlantillasGrid", await CfgConjuntoDatosAd.Instance.GetPlantillas());
        }



    }
}
