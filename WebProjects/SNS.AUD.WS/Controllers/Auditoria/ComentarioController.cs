using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class ComentarioController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Comentario/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            RegistroDC model = await RegistroAd.Instance.GetById(id);

            AuditoriaDC aud = await AuditoriaAd.Instance.GetByConjuntoDatosId(model.IdConjuntoDatos);
            if (aud.EEstado == BLL.Enums.EEstadoAuditoria.Finalizada)
                ViewBag.Finalizado = true;
            else
                ViewBag.Finalizado = false;
            return PartialView(new ComentarioDC { IdRegistro = model.Id, IdConjuntoDatos = model.IdConjuntoDatos });
        }
        public async Task<ActionResult> ComentarioGrid(Guid id)
        {
            return PartialView("_ComentarioGrid", await ComentarioAd.Instance.GetList(id));
        }

        public async Task<FileResult> Comentario(Guid id)
        {
            ComentarioDC model = await ComentarioAd.Instance.GetById(id);

            return null;
        }
    }
}
