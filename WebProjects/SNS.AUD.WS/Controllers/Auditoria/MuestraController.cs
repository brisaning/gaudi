using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.WS.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class MuestraController : MasterController
    {
        public async Task<ActionResult> Get(Guid id)
        {
            string path = ControllerContext.HttpContext.Server.MapPath("~");
            ConjuntoDatosDC cd = await ConjuntoDatosAd.Instance.GetById(id);
            byte[] model = await MuestraAd.Instance.GetPlantilla(id, path, Username);
            //cambio de nombre del archivo
            CriterioDC cri1 = await CriterioAd.Instance.GetById(cd.IdCriterio);
            return File(model, System.Net.Mime.MediaTypeNames.Application.Octet, "Criterio " + cri1.Orden + " - ID " + cd.Orden + " - " + cd.Nombre.Substring(0, Math.Min(100, cd.Nombre.Length)) + ".xlsx");
        }

        public async Task<ActionResult> Plantilla(Guid id)
        {
            try
            {
                string path = ControllerContext.HttpContext.Server.MapPath("~");
                CfgConjuntoDatosDC cd = await CfgConjuntoDatosAd.Instance.GetById(id);
                byte[] model = await MuestraAd.Instance.GetCfgPlantilla(id, path, Username);
                //cambio de nombre del archivo
                CfgCriterioDC cri = await CfgCriterioAd.Instance.GetById(cd.IdCfgCriterio);
                return File(model, System.Net.Mime.MediaTypeNames.Application.Octet, "Criterio " + cri.Orden + " - ID " + cd.Orden + " - " + cd.Nombre.Substring(0, Math.Min(100, cd.Nombre.Length)) + ".xlsx");
            }
            catch (Exception)
            {
                return PartialView("Error", new ErrorModel() { Title = "Error plantilla", Message = new List<string>() { "No se puede generar la plantilla." } });

            }
        }
    }
}
