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
    public class EntidadAuditoraController : MasterController
    {
        public ActionResult Index()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/SubTipoVigilado/List/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView();
        }
        public async Task<ActionResult> EntidadAuditoraGrid()
        {
            return PartialView("_EntidadAuditoraGrid", await EntidadAuditoraAd.Instance.GetList());
        }
        public async Task<ActionResult> Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/EntidadAuditora/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            List<TrTipoVigiladoDC> Tipos = await TrTipoVigiladoAd.Instance.GetList();
            ViewBag.TipoVigilado = Tipos;
            ViewBag.SubTipoVigilado = await TrSubTipoVigiladoAd.Instance.GetList(Tipos.FirstOrDefault().Id);
            return PartialView();
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/EntidadAuditora/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            EntidadAuditoraDC model = await EntidadAuditoraAd.Instance.GetById(id);
            ViewBag.TipoVigilado = await TrTipoVigiladoAd.Instance.GetList();
            ViewBag.SubTipoVigilado = await TrSubTipoVigiladoAd.Instance.GetList(model.IdTrTipo);
            return PartialView(model);
        }
    }
}
