using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgHallazgo")]
    public class ApiCfgHallazgoController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgHallazgoDC>> GetList()
        {
            try
            {
                return await CfgHallazgoAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgHallazgo/{id}")]
        [AuthorizationFilter]
        public async Task<CfgHallazgoDC> GetById(Guid id)
        {
            try
            {
                return await CfgHallazgoAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgHallazgo/Add")]
        [AuthorizationFilter]
        public async Task<CfgHallazgoDC> Add(CfgHallazgoDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgHallazgoAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgHallazgo/Edit")]
        [AuthorizationFilter]
        public async Task<CfgHallazgoDC> Edit(CfgHallazgoDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgHallazgoAd.Instance.Update(model, UserName);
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
