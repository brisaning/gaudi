using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgTipoDato")]
    public class ApiCfgTipoDatoController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgTipoDatoDC>> GetList()
        {
            try
            {
                return await CfgTipoDatoAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgTipoDato/{id}")]
        [AuthorizationFilter]
        public async Task<CfgTipoDatoDC> GetById(Guid id)
        {
            try
            {
                return await CfgTipoDatoAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgTipoDato/Add")]
        [AuthorizationFilter]
        public async Task<CfgTipoDatoDC> Add(CfgTipoDatoDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgTipoDatoAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgTipoDato/Edit")]
        [AuthorizationFilter]
        public async Task<CfgTipoDatoDC> Edit(CfgTipoDatoDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgTipoDatoAd.Instance.Update(model, UserName);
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
        [Route("Api/CfgTipoDato/AddValorTipo")]
        [AuthorizationFilter]
        public async Task<CfgValorTipoDC> AddValorTipo(CfgValorTipoDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgValorTipoAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgTipoDato/EditValorTipo")]
        [AuthorizationFilter]
        public async Task<CfgValorTipoDC> EditValorTipo(CfgValorTipoDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgValorTipoAd.Instance.Update(model, UserName);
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
