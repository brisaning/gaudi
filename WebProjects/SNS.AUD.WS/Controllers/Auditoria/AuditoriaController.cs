using Newtonsoft.Json;
using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class AuditoriaController : MasterController
    {
        public ActionResult Index()
        {
            return PartialView();
        }
        public ActionResult AuditoriaGrid()
        {
            return PartialView("_AuditoriaGrid", AuditoriaAd.Instance.GetListByIdAuditor(UserVigilado.VigiladoId, Username));
        }
        public async Task<ActionResult> Details(Guid id)
        {
            return PartialView(await AuditoriaAd.Instance.GetById(id));
        }
        public async Task<ActionResult> CriteriosGrid(Guid id)
        {
            return PartialView("_CriteriosGrid", await CriterioAd.Instance.GetList(id));
        }
        public async Task<ActionResult> Save(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Auditoria/Save/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await AuditoriaAd.Instance.GetById(id));
        }

        public async Task<ActionResult> RptAuditoria(string id)
        {
            RptDC rpt = new RptDC();

            rpt.Rdlc = "RptAuditoria";
            rpt.TituloReporte = "Reporte de Auditoría";
            rpt.Param.Add("Id", id);
            var srpt = JsonConvert.SerializeObject(rpt);

            return RedirectToAction("RptBase", "Reports", new { srpt = srpt });
        }

        public async Task<ActionResult> AuditoriaFirmado(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Auditoria/AuditoriaFirmadoAdd/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            AuditoriaArchivosDC model = new AuditoriaArchivosDC()
            {
                IdAuditoria = id
            };
            return PartialView(model);
        }

        public async Task<ActionResult> AuditoriaFirmadoGrid(Guid id)
        {
            List<AuditoriaArchivosDC> model = await AuditoriaAd.Instance.AuditoriaArchivosGetById(id);
            return PartialView("_AuditoriaFirmadoGrid", model);
        }

        public async Task<FileResult> AuditoriaDownload(Guid id)
        {
            var model = await AuditoriaAd.Instance.AuditoriaDownload(id);
            var Contenido = Convert.FromBase64String(model.ContenidoArchivo);

            return File(Contenido, System.Net.Mime.MediaTypeNames.Application.Octet, model.Nombre);
        }
    }
}
