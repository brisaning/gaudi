using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgBateria")]
    public class ApiCfgBateriaController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgBateriaDC>> GetList()
        {
            try
            {
                return await CfgBateriaAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgBateria/{id}")]
        [AuthorizationFilter]
        public async Task<CfgBateriaDC> GetById(Guid id)
        {
            try
            {
                return await CfgBateriaAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgBateria/Add")]
        [AuthorizationFilter]
        public async Task<CfgBateriaDC> Add(CfgBateriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgBateriaAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgBateria/Edit")]
        [AuthorizationFilter]
        public async Task<CfgBateriaDC> Edit(CfgBateriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgBateriaAd.Instance.Update(model, UserName);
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
        [Route("Api/CfgBateria/EditCriterio")]
        [AuthorizationFilter]
        public async Task<CfgCriterioBateriaDC> EditCriterio(CfgCriterioBateriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgBateriaAd.Instance.EditCriterio(model, UserName);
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
