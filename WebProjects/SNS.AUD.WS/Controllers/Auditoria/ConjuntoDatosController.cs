using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class ConjuntoDatosController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            var model = await ConjuntoDatosAd.Instance.GetById(id);
            //if ((model.EEstado == BLL.Enums.EEstadoConjuntoDatos.Desarrollo || model.EEstado == BLL.Enums.EEstadoConjuntoDatos.Correccion)
            //    && !model.Muestra)
            //    return PartialView(model);

            //if (model.EEstado == BLL.Enums.EEstadoConjuntoDatos.Desarrollo && model.Muestra)
            //    return await _Muestra(model);

            //Cuando se va a corregir una muestra que no fué suministrada por la EPS
            if (model.EEstado == BLL.Enums.EEstadoConjuntoDatos.Correccion && model.Muestra)
            {
                var Muestra = await MuestraAd.Instance.GetById(model.Id);
                var Registros = await RegistroAd.Instance.GetList(model.Id);

                if (Muestra == null && (Registros == null || Registros.Count == 0))
                    return await _Muestra(model);
            }

            if ((model.EEstado == BLL.Enums.EEstadoConjuntoDatos.Muestreo || model.EEstado == BLL.Enums.EEstadoConjuntoDatos.Correccion) && model.Muestra)
                return PartialView(model);

            if ( model.Muestra && (model.EEstado != BLL.Enums.EEstadoConjuntoDatos.Correccion && model.EEstado != BLL.Enums.EEstadoConjuntoDatos.Finalizado && model.EEstado != BLL.Enums.EEstadoConjuntoDatos.Verificacion))
                return await _Muestra(model);
            //if (model.EEstado == BLL.Enums.EEstadoConjuntoDatos.Verificacion && model.Muestra)
            if (model.EEstado == BLL.Enums.EEstadoConjuntoDatos.Verificacion)
            { return PartialView("Resumen", model); }
            else
            { return PartialView(model); }
        }

        public async Task<ActionResult> Verificacion(Guid id)
        {
            var model = await ConjuntoDatosAd.Instance.GetById(id);
            return PartialView(model);
        }

        public async Task<ActionResult> _Muestra(ConjuntoDatosDC model)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Muestra/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.ConjuntoDatos = model;
            ViewBag.Muestra = await CfgMuestraAd.Instance.GetList(model.IdCfgConjuntoDatos);
            return PartialView("Muestra", new MuestraDC() { IdConjuntoDatos = model.Id, SinPlantilla = false });
        }
        public async Task<ActionResult> RegistroGrid(Guid id)
        {
            AuditoriaDC aud = await AuditoriaAd.Instance.GetByConjuntoDatosId(id);
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.FechaFin = aud.FechaFin.ToString("dd/MM/yyyy");
            ViewBag.FechaInicial = aud.FechaInicio.Value.ToString("dd/MM/yyyy");
            ViewBag.Columns = await ColumnaAd.Instance.GetList(id);
            ViewBag.Noaplica = false;

            if ( await RegistroAd.Instance.Count(id)==1)
            {
                var aux = await RegistroAd.Instance.GetList(id);
                if(aux.FirstOrDefault().Noaplica)
                    ViewBag.Noaplica = true;

            }
            if (aud.EEstado == BLL.Enums.EEstadoAuditoria.Finalizada)
                ViewBag.Finalizado = true;
            else
                ViewBag.Finalizado = false;


            return PartialView("_RegistroGrid", await ConjuntoDatosAd.Instance.GetGrid(id));

        }
        public async Task<ActionResult> ResumenGrid(Guid id)
        {
            return PartialView("_ResumenGrid", await ConjuntoDatosAd.Instance.GetEvalConjuntoDatos(id));
        }
        public async Task<ActionResult> Save(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/ConjuntoDatos/Save/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await ConjuntoDatosAd.Instance.GetById(id));
        }
        public async Task<ActionResult> Aprove(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/ConjuntoDatos/Aprove/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await ConjuntoDatosAd.Instance.GetById(id));
        }
        public async Task<ActionResult> Fix(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/ConjuntoDatos/Fix/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await ConjuntoDatosAd.Instance.GetById(id));
        }
        public async Task<ActionResult> Add(Guid id)
        {
            GnVigiladoDC v = await GnVigiladoAd.Instance.GetById(UserVigilado.VigiladoId);

            ViewBag.ApiUrl = GetApiUrl("/Api/ConjuntoDatos/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.ValApiUrl = GetApiUrl("/Api/ConjuntoDatos/Validate/");
            ViewBag.ValApiToken = GetToken(ViewBag.ValApiUrl);
            ViewBag.munApiUrl = GetApiUrl("Api/Municipio/List/");
            ViewBag.munApiToken = GetToken(ViewBag.ApiUrl);


            RegistroXML model = await ConjuntoDatosAd.Instance.GetEmpyRegistroXML(id);
            AuditoriaDC aud = await AuditoriaAd.Instance.GetByConjuntoDatosId(model.IdConjuntoDatos);
            ViewBag.FechaInicio = aud.FechaInicio;
            ViewBag.FechaFin = aud.FechaFin;
            foreach (ColumnaXML col in model.Columnas.Where(p => p.Tipo == BLL.Enums.ETipoDato.Municipio))
            {
                byte idDpto = 0;
                int idMun = 0;
                if (string.IsNullOrEmpty(col.Valor))
                {
                    idDpto = byte.Parse(v.IdTrMunicipio.ToString().Substring(0, 2));
                    idMun = v.IdTrMunicipio;
                }
                else
                {
                    idDpto = byte.Parse(col.Valor.Substring(0, 2));
                    idMun = int.Parse(col.Valor);
                }

                ViewData["Dpto" + col.Orden] = new SelectList(await TrDepartamentoAd.Instance.GetList(), "Id", "Nombre", idDpto);
                ViewData["Mun" + col.Orden] = new SelectList(await TrMunicipioAd.Instance.GetList(idDpto), "Id", "Nombre", idMun);
            }

            return PartialView(model);
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            GnVigiladoDC v = await GnVigiladoAd.Instance.GetById(UserVigilado.VigiladoId);

            ViewBag.ApiUrl = GetApiUrl("/Api/ConjuntoDatos/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.ValApiUrl = GetApiUrl("/Api/ConjuntoDatos/Validate/");
            ViewBag.ValApiToken = GetToken(ViewBag.ValApiUrl);
            ViewBag.munApiUrl = GetApiUrl("Api/Municipio/List/");
            ViewBag.munApiToken = GetToken(ViewBag.ApiUrl);

            RegistroXML model = await ConjuntoDatosAd.Instance.GetRegistroXML(id);
            AuditoriaDC aud = await AuditoriaAd.Instance.GetByConjuntoDatosId(model.IdConjuntoDatos);
            ViewBag.FechaInicio = aud.FechaInicio;
            ViewBag.FechaFin = aud.FechaFin;

            foreach (ColumnaXML col in model.Columnas.Where(p => p.Tipo == BLL.Enums.ETipoDato.Municipio))
            {
                byte idDpto = 0;
                int idMun = 0;
                if (string.IsNullOrEmpty(col.Valor))
                {
                    idDpto = byte.Parse(v.IdTrMunicipio.ToString().Substring(0, 2));
                    idMun = v.IdTrMunicipio;
                }
                else
                {
                    idDpto = byte.Parse(col.Valor.Substring(0, 2));
                    idMun = int.Parse(col.Valor);
                }

                ViewData["Dpto" + col.Orden] = new SelectList(await TrDepartamentoAd.Instance.GetList(), "Id", "Nombre", idDpto);
                ViewData["Mun" + col.Orden] = new SelectList(await TrMunicipioAd.Instance.GetList(idDpto), "Id", "Nombre", idMun);
            }
            return PartialView(model);
        }
    }
}
