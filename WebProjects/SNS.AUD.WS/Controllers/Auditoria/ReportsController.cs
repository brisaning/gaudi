using Newtonsoft.Json;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class ReportsController : MasterController
    {
        /// <summary>
        /// Método para enviar parámetros al control de reportes
        /// </summary>
        /// <param name="id">string de parámetros separados por | 
        /// Primer parámetro: Nombre del reporte RDLC sin extensión
        /// Segundo parámetro o más: parámetros adicionales del reporte
        /// </param>
        /// <returns>Vista con la información a mostrar</returns>
        public async Task<ActionResult> RptBase(string srpt)
        {
            ViewBag.srpt = srpt;
            ViewBag.TituloReporte = JsonConvert.DeserializeObject<RptDC>(srpt).TituloReporte;

            return PartialView();
        }
    }
}