using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgTipoDatoController : MasterController
    {
        public ActionResult Index()
        {
            return PartialView();
        }
        public async Task<ActionResult> CfgTipoDatoGrid()
        {
            return PartialView("_CfgTipoDatoGrid", await CfgTipoDatoAd.Instance.GetList());
        }
        public async Task<ActionResult> CfgValorTipoGrid(Guid? id)
        {
            if (id.HasValue)
                return PartialView("_CfgValorTipoGrid", await CfgValorTipoAd.Instance.GetList(id.Value));
            else
                return PartialView("_CfgValorTipoGrid", new List<CfgValorTipoDC>());
        }
        public ActionResult Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgTipoDato/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView();
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgTipoDato/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await CfgTipoDatoAd.Instance.GetById(id));
        }
        public ActionResult AddValorTipo(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgTipoDato/AddValorTipo/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(new CfgValorTipoDC() { IdCfgTipoDato = id });
        }
        public async Task<ActionResult> EditValorTipo(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgTipoDato/EditValorTipo/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await CfgValorTipoAd.Instance.GetById(id));
        }
    }
}
