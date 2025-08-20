using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/EntidadAuditora")]
    public class ApiEntidadAuditoraController : MasterApi
    {
        [HttpGet]
        public async Task<List<EntidadAuditoraDC>> GetList()
        {
            try
            {
                return await EntidadAuditoraAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/EntidadAuditora/{id}")]
        [AuthorizationFilter]
        public async Task<EntidadAuditoraDC> GetById(Guid id)
        {
            try
            {
                return await EntidadAuditoraAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/EntidadAuditora/Add")]
        [AuthorizationFilter]
        public async Task<EntidadAuditoraDC> Add(EntidadAuditoraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await EntidadAuditoraAd.Instance.Add(model, UserName);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    await ThrowExceptionAsync("No se pudo completar la operación",ex);
                }
            }
            else
                await ShowErrors();

            return null;
        }
        [HttpPost]
        [Route("Api/EntidadAuditora/Edit")]
        [AuthorizationFilter]
        public async Task<EntidadAuditoraDC> Edit(EntidadAuditoraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await EntidadAuditoraAd.Instance.Update(model, UserName);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    await ThrowExceptionAsync("No se pudo completar la operación",ex);
                }
            }
            else
                await ShowErrors();

            return null;
        }
    }
}
