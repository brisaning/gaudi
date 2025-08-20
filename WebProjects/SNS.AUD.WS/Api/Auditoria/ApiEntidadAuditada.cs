using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/EntidadAuditada")]
    public class ApiEntidadAuditadaController : MasterApi
    {
        [HttpGet]
        public async Task<List<EntidadAuditadaDC>> GetList()
        {
            try
            {
                return await EntidadAuditadaAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/EntidadAuditada/{id}")]
        [AuthorizationFilter]
        public async Task<EntidadAuditadaDC> GetById(Guid id)
        {
            try
            {
                return await EntidadAuditadaAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/EntidadAuditada/Add")]
        [AuthorizationFilter]
        public async Task<EntidadAuditadaDC> Add(EntidadAuditadaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await EntidadAuditadaAd.Instance.Add(model, UserName);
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
        [Route("Api/EntidadAuditada/Edit")]
        [AuthorizationFilter]
        public async Task<EntidadAuditadaDC> Edit(EntidadAuditadaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await EntidadAuditadaAd.Instance.Update(model, UserName);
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
