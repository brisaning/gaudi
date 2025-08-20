using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgHallazgoController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            return PartialView(await CfgCriterioAd.Instance.GetById(id));
        }
        public async Task<ActionResult> CfgHallazgoGrid(Guid id)
        {
            return PartialView("_CfgHallazgoGrid", await CfgHallazgoAd.Instance.GetList(id));
        }
        public ActionResult Add(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgHallazgo/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(new CfgHallazgoDC() { IdCfgCriterio = id });
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgHallazgo/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await CfgHallazgoAd.Instance.GetById(id));
        }
    }
}
