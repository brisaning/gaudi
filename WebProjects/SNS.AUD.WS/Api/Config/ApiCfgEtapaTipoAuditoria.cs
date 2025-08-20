using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgEtapaTipoAud")]
    public class ApiCfgEtapaTipoAuditoria : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgEtapaTipoAuditoriaDC>> GetList()
        {
            try
            {
                return await CfgEtapaTipoAuditoriaAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgEtapaTipoAud/{id}")]
        [AuthorizationFilter]
        public async Task<CfgEtapaTipoAuditoriaDC> GetById(Guid id)
        {
            try
            {
                return await CfgEtapaTipoAuditoriaAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgEtapaTipoAud/Add")]
        [AuthorizationFilter]
        public async Task<CfgEtapaTipoAuditoriaDC> Add(CfgEtapaTipoAuditoriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgEtapaTipoAuditoriaAd.Instance.Add(model, UserName);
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
        [HttpPost]
        [Route("Api/CfgEtapaTipoAud/Edit")]
        [AuthorizationFilter]
        public async Task<CfgEtapaTipoAuditoriaDC> Edit(CfgEtapaTipoAuditoriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgEtapaTipoAuditoriaAd.Instance.Update(model, UserName);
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