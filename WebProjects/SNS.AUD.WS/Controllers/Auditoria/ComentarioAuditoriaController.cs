using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class ComentarioAuditoriaController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/ComentarioAuditoria/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            RegistroDC model = await RegistroAd.Instance.GetById(id);

            AuditoriaDC aud = await AuditoriaAd.Instance.GetByConjuntoDatosId(model.IdConjuntoDatos);
            if (aud.EEstado == BLL.Enums.EEstadoAuditoria.Finalizada)
                ViewBag.Finalizado = true;
            //else
            //    ViewBag.Finalizado = false;
            return PartialView(new ComentarioAuditoriaDC { IdAuditoria = model.Id, IdConjuntoDatos = model.IdConjuntoDatos });
        }
        public async Task<ActionResult> ComentarioAuditoriaGrid(Guid id)
        {
            return PartialView("_ComentarioAuditoriaGrid", await ComentarioAuditoriaAd.Instance.GetList(id));
        }

        public async Task<FileResult> ComentarioAuditoria(Guid id)
        {
            ComentarioAuditoriaDC model = await ComentarioAuditoriaAd.Instance.GetById(id);

            return null;
        }
    }
}
