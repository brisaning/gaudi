using SNS.AUD.BLL.Adapters;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgEstandarController : MasterController
    {
        public ActionResult Index()
        {
            return PartialView();
        }

        public async Task<ActionResult> CfgEstandarGrid()
        {
            return PartialView("_CfgEstandarGrid", await CfgEstandarAd.Instance.GetList());
        }
        public async Task<ActionResult> Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgEstandar/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.Componentes = await CfgComponenteAd.Instance.GetList();
            return PartialView();
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgEstandar/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.Componentes = await CfgComponenteAd.Instance.GetList();
            return PartialView(await CfgEstandarAd.Instance.GetById(id));
        }
    }
}
