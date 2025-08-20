using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgColumna")]
    public class ApiCfgColumnaController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgColumnaDC>> GetList()
        {
            try
            {
                return await CfgColumnaAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgColumna/{id}")]
        [AuthorizationFilter]
        public async Task<CfgColumnaDC> GetById(Guid id)
        {
            try
            {
                return await CfgColumnaAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgColumna/Add")]
        [AuthorizationFilter]
        public async Task<CfgColumnaDC> Add(CfgColumnaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgColumnaAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgColumna/Edit")]
        [AuthorizationFilter]
        public async Task<CfgColumnaDC> Edit(CfgColumnaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgColumnaAd.Instance.Update(model, UserName);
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
