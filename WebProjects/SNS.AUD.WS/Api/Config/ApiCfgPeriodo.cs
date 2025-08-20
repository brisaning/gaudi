using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api.Config
{
    [Route("Api/CfgPeriodo")]
    public class ApiCfgPeriodoController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgPeriodoDC>> GetList()
        {
            try
            {
                return await CfgPeriodoAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgPeriodo/{id}")]
        [AuthorizationFilter]
        public async Task<CfgPeriodoDC> GetById(Guid id)
        {
            try
            {
                return await CfgPeriodoAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgPeriodo/Add")]
        [AuthorizationFilter]
        public async Task<CfgPeriodoDC> Add(CfgPeriodoDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgPeriodoAd.Instance.Add(model, UserName);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    await ThrowExceptionAsync("No se pudo completar la operación", ex);
                }
            }
            else
                await ShowErrors();

            return null;
        }
        [HttpPost]
        [Route("Api/CfgPeriodo/Edit")]        
        [AuthorizationFilter]
        public async Task<CfgPeriodoDC> Edit(CfgPeriodoDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgPeriodoAd.Instance.Update(model, UserName);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    await ThrowExceptionAsync("No se pudo completar la operación", ex);
                }
            }
            else
                await ShowErrors();

            return null;
        }
    }
}