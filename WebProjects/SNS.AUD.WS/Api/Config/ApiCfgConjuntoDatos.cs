using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgConjuntoDatos")]
    public class ApiCfgConjuntoDatosController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgConjuntoDatosDC>> GetList()
        {
            try
            {
                return await CfgConjuntoDatosAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgConjuntoDatos/{id}")]
        [AuthorizationFilter]
        public async Task<CfgConjuntoDatosDC> GetById(Guid id)
        {
            try
            {
                return await CfgConjuntoDatosAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgConjuntoDatos/Add")]
        [AuthorizationFilter]
        public async Task<CfgConjuntoDatosDC> Add(CfgConjuntoDatosDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgConjuntoDatosAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgConjuntoDatos/Edit")]
        [AuthorizationFilter]
        public async Task<CfgConjuntoDatosDC> Edit(CfgConjuntoDatosDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgConjuntoDatosAd.Instance.Update(model, UserName);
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
