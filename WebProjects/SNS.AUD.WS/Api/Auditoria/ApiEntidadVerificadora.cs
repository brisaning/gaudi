using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/EntidadVerificadora")]
    public class ApiEntidadVerificadoraController : MasterApi
    {
        [HttpGet]
        public async Task<List<EntidadVerificadoraDC>> GetList()
        {
            try
            {
                return await EntidadVerificadoraAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/EntidadVerificadora/{id}")]
        [AuthorizationFilter]
        public async Task<EntidadVerificadoraDC> GetById(Guid id)
        {
            try
            {
                return await EntidadVerificadoraAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/EntidadVerificadora/Add")]
        [AuthorizationFilter]
        public async Task<EntidadVerificadoraDC> Add(EntidadVerificadoraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await EntidadVerificadoraAd.Instance.Add(model, UserName);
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
        [Route("Api/EntidadVerificadora/Edit")]
        [AuthorizationFilter]
        public async Task<EntidadVerificadoraDC> Edit(EntidadVerificadoraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await EntidadVerificadoraAd.Instance.Update(model, UserName);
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
