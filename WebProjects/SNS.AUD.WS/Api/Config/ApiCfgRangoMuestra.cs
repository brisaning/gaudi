using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgRangoMuestra")]
    public class ApiCfgRangoMuestraController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgRangoMuestraDC>> GetList()
        {
            try
            {
                return await CfgRangoMuestraAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgRangoMuestra/{id}")]
        [AuthorizationFilter]
        public async Task<CfgRangoMuestraDC> GetById(Guid id)
        {
            try
            {
                return await CfgRangoMuestraAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgRangoMuestra/Add")]
        [AuthorizationFilter]
        public async Task<CfgRangoMuestraDC> Add(CfgRangoMuestraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgRangoMuestraAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgRangoMuestra/Edit")]
        [AuthorizationFilter]
        public async Task<CfgRangoMuestraDC> Edit(CfgRangoMuestraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgRangoMuestraAd.Instance.Update(model, UserName);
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
