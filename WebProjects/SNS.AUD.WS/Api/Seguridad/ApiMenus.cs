using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Adapters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/Menus")]
    public class ApiMenusController : MasterApi
    {
        [HttpGet]
        public async Task<List<MenuDC>> GetList()
        {
            try
            {
                return await MenuAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw ex;
            }
        }
        [HttpGet]
        public async Task<List<MenuDC>> GetList(Guid idModulo)
        {
            try
            {
                return await MenuAd.Instance.GetList(idModulo);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw ex;
            }
        }
        [HttpGet]
        [Route("Api/Menus/{id}")]
        [AuthorizationFilter]
        public async Task<MenuDC> GetById(Guid id)
        {
            try
            {
                return await MenuAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw ex;
            }
        }
        [HttpPost]
        [Route("Api/Menus/Add")]
        [AuthorizationFilter]
        public async Task<MenuDC> Add(MenuDC Menu)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await MenuAd.Instance.Add(Menu, UserName);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    await ThrowExceptionAsync("No se pudo completar la operación",ex);
                }
            }
            else
            {
                await ShowErrors();
            }
            return null;
        }
        [HttpPost]
        [Route("Api/Menus/Edit")]
        [AuthorizationFilter]
        public async Task<MenuDC> Edit(MenuDC Menu)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await MenuAd.Instance.Update(Menu, UserName);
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
        [Route("Api/Menus/Rol")]
        [AuthorizationFilter]
        public async Task<MenuRolDC> EditRol(MenuRolDC menuRol)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await MenuAd.Instance.EditRol(menuRol, UserName);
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
