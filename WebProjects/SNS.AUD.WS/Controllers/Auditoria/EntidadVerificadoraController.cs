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
    public class EntidadVerificadoraController : MasterController
    {
        public async Task<ActionResult> EntidadVerificadoraGrid(Guid? id)
        {
            if (id.HasValue)
                return PartialView("_EntidadVerificadoraGrid", await EntidadVerificadoraAd.Instance.GetList(id.Value));

            return PartialView("_EntidadVerificadoraGrid", new List<EntidadVerificadoraDC>());
        }
        public async Task<ActionResult> Add(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/EntidadVerificadora/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            List<TrTipoVigiladoDC> Tipos = await TrTipoVigiladoAd.Instance.GetList();
            ViewBag.TipoVigilado = Tipos;
            ViewBag.SubTipoVigilado = await TrSubTipoVigiladoAd.Instance.GetList(Tipos.FirstOrDefault().Id);
            return PartialView(new EntidadVerificadoraDC() { IdEntidadAuditora = id });
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/EntidadVerificadora/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            EntidadVerificadoraDC model = await EntidadVerificadoraAd.Instance.GetById(id);
            ViewBag.TipoVigilado = await TrTipoVigiladoAd.Instance.GetList();
            ViewBag.SubTipoVigilado = await TrSubTipoVigiladoAd.Instance.GetList(model.IdTrTipo);
            return PartialView(model);
        }
    }
}
