using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/Criterio")]
    public class ApiCriterioController : MasterApi
    {
        [HttpGet]
        public async Task<List<CriterioDC>> GetList()
        {
            try
            {
                return await CriterioAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/Criterio/{id}")]
        [AuthorizationFilter]
        public async Task<CriterioDC> GetById(Guid id)
        {
            try
            {
                return await CriterioAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/Criterio/Save")]
        [AuthorizationFilter]
        public async Task<CriterioDC> Save(CriterioDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoCriterio.Verificacion;
                    return await CriterioAd.Instance.UpdateState(model, UserName);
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
        [Route("Api/Criterio/Fix")]
        [AuthorizationFilter]
        public async Task<CriterioDC> Fix(CriterioDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoCriterio.Correccion;
                    return await CriterioAd.Instance.UpdateState(model, UserName);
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
        [Route("Api/Criterio/Aprove")]
        [AuthorizationFilter]
        public async Task<CriterioDC> Aprove(CriterioDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoCriterio.Finalizado;
                    return await CriterioAd.Instance.UpdateState(model, UserName);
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
