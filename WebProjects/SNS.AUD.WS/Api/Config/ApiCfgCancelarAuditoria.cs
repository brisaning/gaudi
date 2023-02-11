using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SNS.AUD.WS.Api.Config
{
    [Route("Api/CfgCancelarAuditoria")]
    public class ApiCfgCancelarAuditoriaController : MasterApi
    {
        [HttpGet]
        public  List<AuditoriaSnsDC> GetList()
        {
            try
            {
                return CfgCancelarAuditoriasAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                 ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
    }
}