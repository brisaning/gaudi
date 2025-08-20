using Newtonsoft.Json;
using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class VerificacionController : MasterController
    {
        public ActionResult Index()
        {
            return PartialView();
        }
        public ActionResult VerificacionGrid()
        {
            return PartialView("_VerificacionGrid", AuditoriaAd.Instance.GetListByVerificador(UserVigilado.VigiladoId, Username));
        }
        public async Task<ActionResult> Details(Guid id)
        {
            var auditoria = await AuditoriaAd.Instance.GetById(id);
            ViewBag.estado = auditoria.Estado;
            return PartialView(auditoria);
        }
        public async Task<ActionResult> CriteriosGrid(Guid id)
        {
            return PartialView("_CriteriosGrid", await CriterioAd.Instance.GetList(id));
        }
        public async Task<ActionResult> Aprove(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Auditoria/Aprove/");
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

        public async Task<ActionResult> VeriAuditoriaFirmado(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Auditoria/AuditoriaFirmadoAdd/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            AuditoriaArchivosDC model = new AuditoriaArchivosDC()
            {
                IdAuditoria = id
            };
            return PartialView(model);
        }

        public async Task<ActionResult> VeriAuditoriaFirmadoGrid(Guid id)
        {
            List<AuditoriaArchivosDC> model = await AuditoriaAd.Instance.AuditoriaFirmadoGetById(id);
            return PartialView("_VeriAuditoriaFirmadoGrid", model);
        }


        public async Task<FileResult> AuditoriaDownload(Guid id)
        {
            var model = await AuditoriaAd.Instance.AuditoriaDownload(id);
            var Contenido = Convert.FromBase64String(model.ContenidoArchivo);

            return File(Contenido, System.Net.Mime.MediaTypeNames.Application.Octet, model.Nombre);
        }


        public async Task<ActionResult> VeriAuditoriaArchivos(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Auditoria/AuditoriaArchivosAdd/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            //List<ETipoArchivo> tipos = new List<ETipoArchivo>() { ETipoArchivo.Resolucion, ETipoArchivo.Acto };
            List<ETipoArchivo> tipos = new List<ETipoArchivo>() { ETipoArchivo.Acta, ETipoArchivo.Acto };

            //Combo con tipos de archivo de resolución y acto
            ViewBag.TipoArchivo = (await AuditoriaAd.Instance.GetTipoArchivos()).Where(x => tipos.Exists(y => y.ToString() == x.Codigo));

            //Cargar modelo
            AuditoriaArchivosDC model = new AuditoriaArchivosDC()
            {
                IdAuditoria = id
            };
            return PartialView(model);
        }
        public async Task<ActionResult> VeriAuditoriaArchivosGrid(Guid id)
        {
            var model = await AuditoriaAd.Instance.AuditoriaArchivosGetById(id);
            return PartialView("_VeriAuditoriaArchivosGrid", model);
        }

             public async Task<ActionResult> verHistoriaAuditoria(Guid id)
        {
            AuditoriaArchivosDC model = new AuditoriaArchivosDC()
            {
                IdAuditoria = id
            };
            return PartialView(model);

        }


        public ActionResult VerHistoricoAuditoriaGrid(Guid id)
        {
            return PartialView("_VerHistoricoAuditoriaGrid", AuditoriaAd.Instance.GetListHistoricoXAuditoria(id));
        }

    }
}
