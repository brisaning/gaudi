using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgCriterio")]
    public class ApiCfgCriterioController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgCriterioDC>> GetList()
        {
            try
            {
                return await CfgCriterioAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgCriterio/{id}")]
        [AuthorizationFilter]
        public async Task<CfgCriterioDC> GetById(Guid id)
        {
            try
            {
                return await CfgCriterioAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgCriterio/Add")]
        [AuthorizationFilter]
        public async Task<CfgCriterioDC> Add(CfgCriterioDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgCriterioAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgCriterio/Edit")]
        [AuthorizationFilter]
        public async Task<CfgCriterioDC> Edit(CfgCriterioDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgCriterioAd.Instance.Update(model, UserName);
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
