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
    public class EntidadAuditadaController : MasterController
    {
        public async Task<ActionResult> EntidadAuditadaGrid(Guid? id)
        {
            if (id.HasValue)
                return PartialView("_EntidadAuditadaGrid", await EntidadAuditadaAd.Instance.GetList(id.Value));

            return PartialView("_EntidadAuditadaGrid", new List<EntidadAuditadaDC>());
        }
        public async Task<ActionResult> Add(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/EntidadAuditada/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            List<TrTipoVigiladoDC> Tipos = await TrTipoVigiladoAd.Instance.GetList();
            ViewBag.TipoVigilado = Tipos;
            ViewBag.SubTipoVigilado = await TrSubTipoVigiladoAd.Instance.GetList(Tipos.FirstOrDefault().Id);
            return PartialView(new EntidadAuditadaDC() { IdEntidadAuditora = id });
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/EntidadAuditada/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            EntidadAuditadaDC model = await EntidadAuditadaAd.Instance.GetById(id);
            ViewBag.TipoVigilado = await TrTipoVigiladoAd.Instance.GetList();
            ViewBag.SubTipoVigilado = await TrSubTipoVigiladoAd.Instance.GetList(model.IdTrTipo);
            return PartialView(model);
        }
    }
}
