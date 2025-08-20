using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgConjuntoDatosController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            return PartialView(await CfgCriterioAd.Instance.GetById(id));
        }
        public async Task<ActionResult> CfgConjuntoDatosGrid(Guid id)
        {
            return PartialView("_CfgConjuntoDatosGrid", await CfgConjuntoDatosAd.Instance.GetList(id));
        }
        public async Task<ActionResult> CfgColumnasGrid(Guid id)
        {
            return PartialView("_CfgColumnas", await CfgColumnaAd.Instance.GetList(id));
        }
        public ActionResult Add(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgConjuntoDatos/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(new CfgConjuntoDatosDC() { IdCfgCriterio = id });
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgConjuntoDatos/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await CfgConjuntoDatosAd.Instance.GetById(id));
        }
    }
}
