using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Adapters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/Modulos")]
    public class ApiModulosController : MasterApi
    {
        [HttpGet]
        public async Task<List<ModuloDC>> GetList()
        {
            try
            {
                return await ModuloAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/Modulos/{id}")]
        [AuthorizationFilter]
        public async Task<ModuloDC> GetById(Guid id)
        {
            try
            {
                return await ModuloAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/Modulos/Add")]
        [AuthorizationFilter]
        public async Task<ModuloDC> Add(ModuloDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await ModuloAd.Instance.Add(model, UserName);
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
        [Route("Api/Modulos/Edit")]
        [AuthorizationFilter]
        public async Task<ModuloDC> Edit(ModuloDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await ModuloAd.Instance.Update(model, UserName);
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
        [Route("Api/Modulos/Rol")]
        [AuthorizationFilter]
        public async Task<ModuloRolDC> EditRol(ModuloRolDC moduloRol)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await ModuloAd.Instance.EditRol(moduloRol, UserName);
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
