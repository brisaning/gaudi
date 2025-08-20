using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgValidacion")]
    public class ApiCfgValidacionController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgValidacionDC>> GetList()
        {
            try
            {
                return await CfgValidacionAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgValidacion/{id}")]
        [AuthorizationFilter]
        public async Task<CfgValidacionDC> GetById(Guid id)
        {
            try
            {
                return await CfgValidacionAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgValidacion/Add")]
        [AuthorizationFilter]
        public async Task<CfgValidacionDC> Add(CfgValidacionDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgValidacionAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgValidacion/Edit")]
        [AuthorizationFilter]
        public async Task<CfgValidacionDC> Edit(CfgValidacionDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgValidacionAd.Instance.Update(model, UserName);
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
