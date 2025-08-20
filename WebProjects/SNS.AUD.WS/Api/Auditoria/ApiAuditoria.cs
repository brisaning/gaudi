using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/Auditoria")]
    public class ApiAuditoriaController : MasterApi
    {
        [HttpGet]
        public async Task<List<AuditoriaDC>> GetList()
        {
            try
            {
                return await AuditoriaAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/Auditoria/{id}")]
        [AuthorizationFilter]
        public async Task<AuditoriaDC> GetById(Guid id)
        {
            try
            {
                return await AuditoriaAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/Auditoria/Add")]
        [AuthorizationFilter]
        public async Task<AuditoriaDC> Add(AuditoriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await AuditoriaAd.Instance.Add(model, UserName);   
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    await ThrowExceptionAsync("Por favor verificar, ya existe una auditoria con la selección actual", ex);
                }
            }
            else
                await ShowErrors();

            return null;
        }
        [HttpPost]
        [Route("Api/Auditoria/Edit")]
        [AuthorizationFilter]
        public async Task<AuditoriaDC> Edit(AuditoriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await AuditoriaAd.Instance.Update(model, UserName);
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
        [Route("Api/Auditoria/Save")]
        [AuthorizationFilter]
        public async Task<AuditoriaDC> Save(AuditoriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoAuditoria.Verificacion;
                    return await AuditoriaAd.Instance.UpdateState(model, UserName);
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
        [Route("Api/Auditoria/Aprove")]
        [AuthorizationFilter]
        public async Task<AuditoriaDC> Aprove(AuditoriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Estado = (int)BLL.Enums.EEstadoAuditoria.Finalizada;
                    return await AuditoriaAd.Instance.UpdateState(model, UserName);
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
        [Route("Api/Auditoria/AuditoriaFirmadoAdd")]
        [AuthorizationFilter]
        public async Task<AuditoriaArchivosDC> AuditoriaFirmadoAdd(AuditoriaArchivosDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await AuditoriaAd.Instance.AuditoriaFirmadoAdd(model, UserName);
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
        [Route("Api/Auditoria/AuditoriaArchivosAdd")]
        [AuthorizationFilter]
        public async Task<AuditoriaArchivosDC> AuditoriaArchivosAdd(AuditoriaArchivosDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await AuditoriaAd.Instance.AuditoriaArchivosAdd(model, UserName);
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
