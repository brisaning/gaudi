using SNS.AUD.BLL.Adapters;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgCriterioController : MasterController
    {
        public ActionResult Index()
        {
            return PartialView();
        }
        public async Task<ActionResult> CfgCriterioGrid()
        {
            return PartialView("_CfgCriterioGrid", await CfgCriterioAd.Instance.GetList());
        }
        public async Task<ActionResult> Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgCriterio/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.CfgEstandar = await CfgEstandarAd.Instance.GetList();
            return PartialView();
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgCriterio/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.CfgEstandar = await CfgEstandarAd.Instance.GetList();
            return PartialView(await CfgCriterioAd.Instance.GetById(id));
        }
    }
}
