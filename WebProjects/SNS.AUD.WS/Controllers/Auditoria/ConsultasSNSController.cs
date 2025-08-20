using Newtonsoft.Json;
using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;


namespace SNS.AUD.WS.Controllers.Auditoria
{
    public class ConsultasSNSController : MasterController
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
            return PartialView(await AuditoriaAd.Instance.GetById(id));
        }
        public async Task<ActionResult> VerificacionConsulta(Guid id)
        {
            return PartialView(await CriterioAd.Instance.GetById(id));
        }
        public async Task<ActionResult> ConjuntoDatosGrid(Guid id)
        {
            return PartialView("ConjuntoDatosGrid", await ConjuntoDatosAd.Instance.GetList(id));
        }
        public async Task<ActionResult> CriteriosGrid(Guid id)
        {
            return PartialView("_CriteriosGrid", await CriterioAd.Instance.GetList(id));
        }
        public async Task<ActionResult> ConsultaCD(Guid id)
        {
            var model = await ConjuntoDatosAd.Instance.GetById(id);
            return PartialView(model);
        }
        public async Task<ActionResult> RegistroGrid(Guid id)
        {
            AuditoriaDC aud = await AuditoriaAd.Instance.GetByConjuntoDatosId(id);
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.FechaFin = aud.FechaFin.ToString("dd/MM/yyyy");
            ViewBag.FechaInicial = aud.FechaInicio.Value.ToString("dd/MM/yyyy");
            ViewBag.Columns = await ColumnaAd.Instance.GetList(id);
            ViewBag.Noaplica = false;

            if (await RegistroAd.Instance.Count(id) == 1)
            {
                var aux = await RegistroAd.Instance.GetList(id);
                if (aux.FirstOrDefault().Noaplica)
                    ViewBag.Noaplica = true;

            }

            return PartialView("RegistroGrid", await ConjuntoDatosAd.Instance.GetGrid(id));

        }
        public async Task<ActionResult> ResumenGrid(Guid id)
        {
            return PartialView("ResumenGrid", await ConjuntoDatosAd.Instance.GetEvalConjuntoDatos(id));
        }
        public async Task<ActionResult> DetailsCComentarios(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Comentario/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            RegistroDC model = await RegistroAd.Instance.GetById(id);
            return PartialView(new ComentarioDC { IdRegistro = model.Id, IdConjuntoDatos = model.IdConjuntoDatos });
        }
        public async Task<ActionResult> ComentarioGrid(Guid id)
        {
            return PartialView("ComentarioGrid", await ComentarioAd.Instance.GetList(id));
        }
        public async Task<ActionResult> DetailsCSoporte(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Soporte/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            RegistroDC model = await RegistroAd.Instance.GetById(id);
            return PartialView(new SoporteDC { IdRegistro = model.Id, IdConjuntoDatos = model.IdConjuntoDatos });
        }
        public async Task<ActionResult> SoporteGrid(Guid id)
        {
            return PartialView("SoporteGrid", await SoporteAd.Instance.GetList(id));
        }

        public async Task<ActionResult> ConsAuditoriaFirmadoGrid(Guid id)
        {
            List<AuditoriaArchivosDC> model = await AuditoriaAd.Instance.AuditoriaFirmadoGetById(id);
            return PartialView("_ConsAuditoriaFirmadoGrid", model);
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

        public async Task<ActionResult> HistoriaAuditoriaConsulta(Guid id)
        {
            AuditoriaArchivosDC model = new AuditoriaArchivosDC()
            {
                IdAuditoria = id
            };
            return PartialView(model);

        }


        public ActionResult ConsultaHistoricoAuditoriaGrid(Guid id)
        {
            return PartialView("_ConsultaHistoricoAuditoriaGrid", AuditoriaAd.Instance.GetListHistoricoXAuditoria(id));
        }

    }
}
