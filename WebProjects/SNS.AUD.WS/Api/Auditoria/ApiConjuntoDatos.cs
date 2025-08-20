using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/ConjuntoDatos")]
    public class ApiConjuntoDatosController : MasterApi
    {
        [HttpGet]
        public async Task<List<ConjuntoDatosDC>> GetList()
        {
            try
            {
                return await ConjuntoDatosAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/ConjuntoDatos/{id}")]
        [AuthorizationFilter]
        public async Task<ConjuntoDatosDC> GetById(Guid id)
        {
            try
            {
                return await ConjuntoDatosAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/ConjuntoDatos/Add")]
        [AuthorizationFilter]
        public async Task<RegistroXML> Add(RegistroXML model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await ConjuntoDatosAd.Instance.Add(model, UserName);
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
        [Route("Api/ConjuntoDatos/Edit")]
        [AuthorizationFilter]
        public async Task<RegistroXML> Edit(RegistroXML model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await ConjuntoDatosAd.Instance.Update(model, UserName);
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
        [Route("Api/ConjuntoDatos/Save")]
        [AuthorizationFilter]
        public async Task<ConjuntoDatosDC> Save(ConjuntoDatosDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoConjuntoDatos.Verificacion;
                    return await ConjuntoDatosAd.Instance.UpdateState(model, UserName);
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
        [Route("Api/ConjuntoDatos/Fix")]
        [AuthorizationFilter]
        public async Task<ConjuntoDatosDC> Fix(ConjuntoDatosDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoConjuntoDatos.Correccion;
                    return await ConjuntoDatosAd.Instance.UpdateState(model, UserName);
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
        [Route("Api/ConjuntoDatos/Aprove")]
        [AuthorizationFilter]
        public async Task<ConjuntoDatosDC> Aprove(ConjuntoDatosDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoConjuntoDatos.Finalizado;
                    return await ConjuntoDatosAd.Instance.UpdateState(model, UserName);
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
        [Route("Api/ConjuntoDatos/Validate")]
        [AuthorizationFilter]
        public async Task<RegistroXML> Validate(RegistroXML model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await ConjuntoDatosAd.Instance.Validate(model,false, UserName);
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
