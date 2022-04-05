using SNS.AUD.BLL.Adapters;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class AuditoriaController : MasterController
    {
        public ActionResult Index()
        {
            return PartialView();
        }
        public ActionResult AuditoriaGrid()
        {
            return PartialView("_AuditoriaGrid", AuditoriaAd.Instance.GetListByIdAuditor(UserVigilado.VigiladoId, Username));
        }
        public async Task<ActionResult> Details(Guid id)
        {
            return PartialView(await AuditoriaAd.Instance.GetById(id));
        }
        public async Task<ActionResult> CriteriosGrid(Guid id)
        {
            return PartialView("_CriteriosGrid", await CriterioAd.Instance.GetList(id));
        }
        public async Task<ActionResult> Save(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Auditoria/Save/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await AuditoriaAd.Instance.GetById(id));
        }

        public async Task<ActionResult> RptAuditoria(Guid id)
        {
            ViewBag.IdAuditoria = id.ToString();
            return PartialView();
        }
    }
}
