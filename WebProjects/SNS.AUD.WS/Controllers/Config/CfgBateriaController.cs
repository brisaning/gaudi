using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgBateriaController : MasterController
    {
        public ActionResult Index()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/SubTipoVigilado/List/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView();
        }

        public async Task<ActionResult> CfgBateriaGrid()
        {
            return PartialView("_CfgBateriaGrid", await CfgBateriaAd.Instance.GetList());
        }
        public async Task<ActionResult> Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgBateria/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            List<TrTipoVigiladoDC> Tipos = await TrTipoVigiladoAd.Instance.GetList();
            ViewBag.TipoVigilado = Tipos;
            ViewBag.SubTipoVigilado = await TrSubTipoVigiladoAd.Instance.GetList(Tipos.FirstOrDefault().Id);

            return PartialView();
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgBateria/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            CfgBateriaDC model = await CfgBateriaAd.Instance.GetById(id);
            ViewBag.TipoVigilado = await TrTipoVigiladoAd.Instance.GetList();
            ViewBag.SubTipoVigilado = await TrSubTipoVigiladoAd.Instance.GetList(model.IdTrTipo);
            return PartialView(model);
        }

        public async Task<ActionResult> EditCriterio(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgBateria/EditCriterio/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await CfgBateriaAd.Instance.GetById(id));
        }

        public ActionResult CfgCriteriosGrid(Guid id)
        {
            return PartialView("_CfgCriteriosGrid", CfgBateriaAd.Instance.GetCriterios(id));
        }
    }
}
