using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/CfgPlantilla")]
    public class ApiCfgPlantillaController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgPlantillaDC>> GetList()
        {
            try
            {
                return await CfgPlantillaAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgPlantilla/{id}")]
        [AuthorizationFilter]
        public async Task<CfgPlantillaDC> GetById(Guid id)
        {
            try
            {
                return await CfgPlantillaAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgPlantilla/Add")]
        [AuthorizationFilter]
        public async Task<CfgPlantillaDC> Add(RegistroXML model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgPlantillaAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgPlantilla/Edit")]
        [AuthorizationFilter]
        public async Task<CfgPlantillaDC> Edit(RegistroXML model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgPlantillaAd.Instance.Update(model, UserName);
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
        [Route("Api/CfgPlantilla/Validate")]
        [AuthorizationFilter]
        public async Task<RegistroXML> Validate(RegistroXML model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgPlantillaAd.Instance.Validate(model, UserName);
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
