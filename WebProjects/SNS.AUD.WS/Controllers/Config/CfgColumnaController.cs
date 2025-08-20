using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgColumnaController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            return PartialView("Index", await CfgConjuntoDatosAd.Instance.GetById(id));
        }
        public async Task<ActionResult> CfgColumnaGrid(Guid id)
        {
            return PartialView("_CfgColumnaGrid", await CfgColumnaAd.Instance.GetList(id));
        }
        public async Task<ActionResult> Add(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgColumna/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.TipoDato = await CfgTipoDatoAd.Instance.GetList();
            return PartialView(new CfgColumnaDC() { IdCfgConjuntoDatos = id });
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgColumna/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.TipoDato = await CfgTipoDatoAd.Instance.GetList();
            return PartialView(await CfgColumnaAd.Instance.GetById(id));
        }
        public async Task<ActionResult> CfgValidacionGrid(Guid id)
        {
            return PartialView("_CfgValidacionGrid", await CfgValidacionAd.Instance.GetList(id));
        }
        public async Task<ActionResult> AddValidacion(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgValidacion/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.CfgColumna = await CfgColumnaAd.Instance.GetList(id);
            ViewBag.Operadores = CfgValidacionAd.Instance.GetOperatorList();
            return PartialView(new CfgValidacionDC() { IdCfgConjuntoDatos = id });
        }
        public async Task<ActionResult> EditValidacion(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgValidacion/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            CfgValidacionDC model = await CfgValidacionAd.Instance.GetById(id);
            ViewBag.CfgColumna = await CfgColumnaAd.Instance.GetList(model.IdCfgConjuntoDatos);
            ViewBag.Operadores = CfgValidacionAd.Instance.GetOperatorList();
            return PartialView(model);
        }

    }
}
