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

        [HttpGet]
        [Route("Api/CfgCancelarAuditoria/{id}")]
        [AuthorizationFilter]
        public  AuditoriaSnsDC GetById(Guid id)
        {
            try
            {
                return CfgCancelarAuditoriasAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                 ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }

        [HttpPost]
        [Route("Api/CfgCancelarAuditoria/Save")]
        [AuthorizationFilter]
        public async Task<AuditoriaSnsDC> Save(AuditoriaSnsDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoAuditoria.Cancelada;
                    return await CfgCancelarAuditoriasAd.Instance.UpdateState(model, UserName);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    await ThrowExceptionAsync("No se pudo completar la operación", ex);
                }
            }
            else
                await ShowErrors();

            return null;
        }
    }
}