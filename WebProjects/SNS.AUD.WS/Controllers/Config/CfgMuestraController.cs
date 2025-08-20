using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgMuestraController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            return PartialView(await CfgConjuntoDatosAd.Instance.GetById(id));
        }

        public async Task<ActionResult> CfgMuestraGrid(Guid id)
        {
            return PartialView("_CfgMuestraGrid", await CfgMuestraAd.Instance.GetList(id));
        }

        public ActionResult Add(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgMuestra/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(new CfgMuestraDC() { IdCfgConjuntoDatos = id });
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgMuestra/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await CfgMuestraAd.Instance.GetById(id));
        }
    }
}
