using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/Soporte")]
    public class ApiSoporteController : MasterApi
    {
        [HttpGet]
        public async Task<List<SoporteDC>> GetList(Guid id)
        {
            try
            {
                return await SoporteAd.Instance.GetList(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/Soporte/Get/{id}")]
        [AuthorizationFilter]
        public async Task<SoporteDC> GetById(Guid id)
        {
            try
            {
                return await SoporteAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/Soporte/Add/")]
        [AuthorizationFilter]
        public async Task<SoporteDC> Add(SoporteDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    await SoporteAd.Instance.Add(model, UserName);
                    return null;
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
        [Route("Api/Soporte/Edit")]
        [AuthorizationFilter]
        public async Task<SoporteDC> Edit(SoporteDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await SoporteAd.Instance.Update(model, UserName);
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
