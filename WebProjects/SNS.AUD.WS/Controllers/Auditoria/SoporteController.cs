using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class SoporteController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Soporte/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            RegistroDC model = await RegistroAd.Instance.GetById(id);
            AuditoriaDC aud = await AuditoriaAd.Instance.GetByConjuntoDatosId(model.IdConjuntoDatos);
            if (aud.EEstado == BLL.Enums.EEstadoAuditoria.Finalizada)
                ViewBag.Finalizado = true;
            else
                ViewBag.Finalizado = false;

            return PartialView(new SoporteDC { IdRegistro = model.Id, IdConjuntoDatos = model.IdConjuntoDatos });
        }
        public async Task<ActionResult> SoporteGrid(Guid id)
        {
            return PartialView("_SoporteGrid", await SoporteAd.Instance.GetList(id));
        }

        public async Task<FileResult> Soporte(Guid id)
        {
            SoporteDC model = await SoporteAd.Instance.GetById(id);

            return null;
        }

        public async Task<FileResult> Get(Guid id)
        {
            var model = await SoporteAd.Instance.GetById(id);
            return File(model.Archivo, System.Net.Mime.MediaTypeNames.Application.Octet, model.NombreArchivo);
        }
    }
}
