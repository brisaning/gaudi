using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.WS.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CriterioController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            return PartialView(await CriterioAd.Instance.GetById(id));
        }

        public async Task<ActionResult> Verificacion(Guid id)
        {
            return PartialView(await CriterioAd.Instance.GetById(id));
        }

        public async Task<ActionResult> ConjuntoDatosGrid(Guid id)
        {
            return PartialView("_ConjuntoDatosGrid", await ConjuntoDatosAd.Instance.GetList(id));
        }
        public async Task<ActionResult> Save(Guid id)
        {
            List<ConjuntoDatosDC> cd = await ConjuntoDatosAd.Instance.GetList(id);

            // Se comentarean las dos lineas para validar por estado de criterio
            //if (0 < cd.Count(p => p.EEstado != BLL.Enums.EEstadoConjuntoDatos.Verificacion))
            //    return PartialView("_SaveError", new ErrorModel() { Title = "Información Incompleta", Message = new List<string>() { "Por favor diligencie y guarde toda la información solicitada" } });
            if ((cd.Count(p => p.EEstado == BLL.Enums.EEstadoConjuntoDatos.Desarrollo) +
                 cd.Count(p => p.EEstado == BLL.Enums.EEstadoConjuntoDatos.Correccion) +
                 cd.Count(p => p.EEstado == BLL.Enums.EEstadoConjuntoDatos.Muestreo)) > 0)
                return PartialView("_SaveError", new ErrorModel() { Title = "Información Incompleta", Message = new List<string>() { "Por favor diligencie y guarde toda la información solicitada" } });
            CriterioDC model = await CriterioAd.Instance.GetById(id);

            ViewBag.ApiUrl = GetApiUrl("/Api/Criterio/Save/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            var e = await ConjuntoDatosAd.Instance.GetEvalConjuntoDatosByCriterio(id);
            if (0 < e.Sum(p => p.NoCumple))
            {

                model.Hallazgos = await CriterioAd.Instance.GetHallazgos(model.Id, Username);
                return PartialView("Hallazgo", model);
            }

            return PartialView(model);
        }

        public async Task<ActionResult> Aprove(Guid id)
        {
            List<ConjuntoDatosDC> cd = await ConjuntoDatosAd.Instance.GetList(id);

            if (0 < cd.Count(p => p.EEstado != BLL.Enums.EEstadoConjuntoDatos.Finalizado && p.EEstado != BLL.Enums.EEstadoConjuntoDatos.Correccion))
                return PartialView("_SaveError", new ErrorModel() { Title = "Inforación Incompleta", Message = new List<string>() { "Por favor verifique toda la información solicitada" } });

            CriterioDC model = await CriterioAd.Instance.GetById(id);

            ViewBag.ApiUrl = GetApiUrl("/Api/Criterio/Aprove/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

            var e = await ConjuntoDatosAd.Instance.GetEvalConjuntoDatosByCriterio(id);
            model.Hallazgos = await CriterioAd.Instance.GetHallazgos(model.Id, Username);
            return PartialView(model);
        }

        public async Task<ActionResult> HallazgosGrid(Guid id)
        {
            return PartialView("_HallazgosGrid", await ConjuntoDatosAd.Instance.GetList(id));
        }

    }
}
