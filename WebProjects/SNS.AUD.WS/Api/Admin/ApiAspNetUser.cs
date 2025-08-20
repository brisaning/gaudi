using SNS.SSO.BLL.Adapters;
using SNS.SSO.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/AspNetUser")]
    public class ApiAspNetUserController : MasterApi
    {
        [HttpGet]
        public async Task<List<AspNetUsersDC>> GetList()
        {
            try
            {
                return await AspNetUserAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/AspNetUser/{id}")]
        [AuthorizationFilter]
        public async Task<AspNetUsersDC> GetById(string id)
        {
            try
            {
                return await AspNetUserAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/AspNetUser/Add")]
        [AuthorizationFilter]
        public async Task<AspNetUsersDC> Add(RegistryDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string Path = System.Web.Hosting.HostingEnvironment.MapPath("~");
                    model.CallBackUrl = HttpUtility.UrlDecode(model.CallBackUrl);
                    if (model.Enum == SSO.BLL.Enums.ETipoRegistro.Interno)
                        return await AspNetUserAd.Instance.AddInterno(model, Path, UserName);
                    else
                        return await AspNetUserAd.Instance.AddExterno(model, Path, UserName);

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
        [Route("Api/AspNetUser/Edit")]
        [AuthorizationFilter]
        public async Task<AspNetUsersDC> Edit(AspNetUsersDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await AspNetUserAd.Instance.Update(model, UserName);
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
        [Route("Api/AspNetUser/VerifyEmail")]
        [AuthorizationFilter]
        public async Task VerifyEmail(VerifyEmailDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string Path = System.Web.Hosting.HostingEnvironment.MapPath("~");
                    model.CallBackUrl = HttpUtility.UrlDecode(model.CallBackUrl);
                    await AspNetUserAd.Instance.VerifyEmail(model, Path, UserName);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    await ThrowExceptionAsync("No se pudo completar la operación",ex);
                }
            }
            else
                await ShowErrors();
        }
        [HttpPost]
        [Route("Api/AspNetUser/Rol")]
        [AuthorizationFilter]
        public async Task<UserRolDC> EditRol(UserRolDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await AspNetUserAd.Instance.EditRol(model, UserName);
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
        [Route("Api/AspNetUser/Vigilado")]
        [AuthorizationFilter]
        public async Task<GnVigiladoUsuarioDC> EditVigilado(GnVigiladoUsuarioDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return AspNetUserAd.Instance.EditVigilado(model, UserName);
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
