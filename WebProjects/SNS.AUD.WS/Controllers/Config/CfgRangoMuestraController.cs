using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgRangoMuestraController : MasterController
    {
        public async Task<ActionResult> CfgRangoMuestraGrid(Guid? id)
        {
            if (id.HasValue)
                return PartialView("_CfgRangoMuestraGrid", await CfgRangoMuestraAd.Instance.GetList(id.Value));

            return PartialView("_CfgRangoMuestraGrid", new List<CfgRangoMuestraDC>());
        }

        public ActionResult Add(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgRangoMuestra/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(new CfgRangoMuestraDC() { IdCfgMuestra = id });
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgRangoMuestra/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await CfgRangoMuestraAd.Instance.GetById(id));
        }
    }
}
