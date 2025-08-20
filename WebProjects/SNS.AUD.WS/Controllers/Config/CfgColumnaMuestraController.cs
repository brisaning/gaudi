using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgColumnaMuestraController : MasterController
    {
        public async Task<ActionResult> CfgColumnaMuestraGrid(Guid id)
        {
            return PartialView("_CfgColumnaMuestraGrid", await CfgColumnaMuestraAd.Instance.GetList(id));
        }
        public async Task<ActionResult> Add(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgColumnaMuestra/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.CfgColumna = await CfgColumnaAd.Instance.GetList(id);
            return PartialView(new CfgColumnaMuestraDC { IdCfgConjuntoDatos = id });
        }
        public async Task<ActionResult> Edit(Guid id, Guid idCfgColumna)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgColumnaMuestra/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.CfgColumna = await CfgColumnaAd.Instance.GetList(id);
            return PartialView(await CfgColumnaMuestraAd.Instance.GetById(id, idCfgColumna));
        }
    }
}
