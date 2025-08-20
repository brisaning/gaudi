using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api.Config
{
    [Route("Api/CfgGrupos")]
    public class ApiCfgGruposController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgGruposDC>> GetList()
        {
            try
            {
                return await CfgGruposAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgGrupos/{id}")]
        [AuthorizationFilter]
        public async Task<CfgGruposDC> GetById(Guid id)
        {
            try
            {
                return await CfgGruposAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgGrupos/Add")]
        [AuthorizationFilter]
        public async Task<CfgGruposDC> Add(CfgGruposDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgGruposAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgGrupos/Edit")]        
        [AuthorizationFilter]
        public async Task<CfgGruposDC> Edit(CfgGruposDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgGruposAd.Instance.Update(model, UserName);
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
        [Route("Api/CfgGrupos/GruposDeptos")]
        [AuthorizationFilter]
        public async Task<CfgGruposDeptosDC> EditGruposDeptos(CfgGruposDeptosDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgGruposDeptosAd.Instance.Update(model, UserName);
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