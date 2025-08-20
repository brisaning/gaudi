using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/Comentario")]
    public class ApiComentarioController : MasterApi
    {
        [HttpGet]
        public async Task<List<ComentarioDC>> GetList(Guid id)
        {
            try
            {
                return await ComentarioAd.Instance.GetList(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/Comentario/Get/{id}")]
        [AuthorizationFilter]
        public async Task<ComentarioDC> GetById(Guid id)
        {
            try
            {
                return await ComentarioAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/Comentario/Add/")]
        [AuthorizationFilter]
        public async Task<ComentarioDC> Add(ComentarioDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    await ComentarioAd.Instance.Add(model, UserName);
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
        [Route("Api/Comentario/Edit")]
        [AuthorizationFilter]
        public async Task<ComentarioDC> Edit(ComentarioDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await ComentarioAd.Instance.Update(model, UserName);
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
