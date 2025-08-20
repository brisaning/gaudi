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
    [Route("Api/CfgCierreAuditoria")]
    public class ApiCfgCierreAuditoriaController : MasterApi
    {
        [HttpGet]
        public  List<AuditoriaCierreSnsDC> GetList()
        {
            try
            {
                return CfgCierreAuditoriasAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                 ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }

        [HttpGet]
        [Route("Api/CfgCierreAuditoria/{id}")]
        [AuthorizationFilter]
        public  AuditoriaCierreSnsDC GetById(Guid id)
        {
            try
            {
                return CfgCierreAuditoriasAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                 ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }

        [HttpPost]
        [Route("Api/CfgCierreAuditoria/Save")]
        [AuthorizationFilter]
        public async Task<AuditoriaCierreSnsDC> Save(AuditoriaCierreSnsDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoAuditoria.CerradaIncumpleCC;
                    return await CfgCierreAuditoriasAd.Instance.UpdateState(model, UserName);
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