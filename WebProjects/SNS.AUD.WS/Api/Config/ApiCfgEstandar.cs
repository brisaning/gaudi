using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Adapters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgEstandar")]
    public class ApiCfgEstandarController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgEstandarDC>> GetList()
        {
            try
            {
                return await CfgEstandarAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgEstandar/{id}")]
        [AuthorizationFilter]
        public async Task<CfgEstandarDC> GetById(Guid id)
        {
            try
            {
                return await CfgEstandarAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgEstandar/Add")]
        [AuthorizationFilter]
        public async Task<CfgEstandarDC> Add(CfgEstandarDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgEstandarAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgEstandar/Edit")]
        [AuthorizationFilter]
        public async Task<CfgEstandarDC> Edit(CfgEstandarDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgEstandarAd.Instance.Update(model, UserName);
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
