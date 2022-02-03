using SNS.AUD.BLL.Adapters;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class VerificacionController : MasterController
    {
        public ActionResult Index()
        {
            return PartialView();
        }
        public ActionResult VerificacionGrid()
        {
            return PartialView("_VerificacionGrid", AuditoriaAd.Instance.GetListByVerificador(UserVigilado.VigiladoId, Username));
        }
        public async Task<ActionResult> Details(Guid id)
        {
            return PartialView(await AuditoriaAd.Instance.GetById(id));
        }
        public async Task<ActionResult> CriteriosGrid(Guid id)
        {
            return PartialView("_CriteriosGrid", await CriterioAd.Instance.GetList(id));
        }
        public async Task<ActionResult> Aprove(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Auditoria/Aprove/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await AuditoriaAd.Instance.GetById(id));
        }
    }
}
