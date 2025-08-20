using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgMuestra")]
    public class ApiCfgMuestraController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgMuestraDC>> GetList()
        {
            try
            {
                return await CfgMuestraAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgMuestra/{id}")]
        [AuthorizationFilter]
        public async Task<CfgMuestraDC> GetById(Guid id)
        {
            try
            {
                return await CfgMuestraAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgMuestra/Add")]
        [AuthorizationFilter]
        public async Task<CfgMuestraDC> Add(CfgMuestraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgMuestraAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgMuestra/Edit")]
        [AuthorizationFilter]
        public async Task<CfgMuestraDC> Edit(CfgMuestraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgMuestraAd.Instance.Update(model, UserName);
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
