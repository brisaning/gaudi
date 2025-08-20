using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Adapters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgComponente")]
    public class ApiCfgComponenteController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgComponenteDC>> GetList()
        {
            try
            {
                return await CfgComponenteAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgComponente/{id}")]
        [AuthorizationFilter]
        public async Task<CfgComponenteDC> GetById(Guid id)
        {
            try
            {
                return await CfgComponenteAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgComponente/Add")]
        [AuthorizationFilter]
        public async Task<CfgComponenteDC> Add(CfgComponenteDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgComponenteAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgComponente/Edit")]
        [AuthorizationFilter]
        public async Task<CfgComponenteDC> Edit(CfgComponenteDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgComponenteAd.Instance.Update(model, UserName);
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
