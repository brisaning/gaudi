using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgColumnaMuestra")]
    public class ApiCfgColumnaMuestraController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgColumnaMuestraDC>> GetList()
        {
            try
            {
                return await CfgColumnaMuestraAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgColumnaMuestra/{id}/{idCfgColumna}")]
        [AuthorizationFilter]
        public async Task<CfgColumnaMuestraDC> GetById(Guid id,Guid idCfgColumna)
        {
            try
            {
                return await CfgColumnaMuestraAd.Instance.GetById(id,idCfgColumna);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgColumnaMuestra/Add")]
        [AuthorizationFilter]
        public async Task<CfgColumnaMuestraDC> Add(CfgColumnaMuestraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgColumnaMuestraAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgColumnaMuestra/Edit")]
        [AuthorizationFilter]
        public async Task<CfgColumnaMuestraDC> Edit(CfgColumnaMuestraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgColumnaMuestraAd.Instance.Update(model, UserName);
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
