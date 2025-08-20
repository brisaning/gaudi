using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SNS.AUD.WS.Api.Config
{
    [Route("Api/CfgEtapa")]
    public class ApiCfgEtapaController : MasterApi
    {
        [HttpGet]
        public async Task<List<CfgEtapaDC>> GetList()
        {
            try
            {
                return await CfgEtapaAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/CfgEtapa/{id}")]
        [AuthorizationFilter]
        public async Task<CfgEtapaDC> GetById(Guid id)
        {
            try
            {
                return await CfgEtapaAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpPost]
        [Route("Api/CfgEtapa/Add")]
        [AuthorizationFilter]
        public async Task<CfgEtapaDC> Add(CfgEtapaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.Activo = true;

                    return await CfgEtapaAd.Instance.Add(model, UserName);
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
        [Route("Api/CfgEtapa/Edit")]
        [AuthorizationFilter]
        public async Task<CfgEtapaDC> Edit(CfgEtapaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgEtapaAd.Instance.Update(model, UserName);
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
        [Route("Api/CfgEtapa/TipoAuditoria")]
        [AuthorizationFilter]
        public async Task<CfgEtapaTipoAuditoriaDC> EditTipoAuditoria(CfgEtapaTipoAuditoriaDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgEtapaAd.Instance.UpdateEtapaTipoAuditoria(model, UserName);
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
        [Route("Api/CfgEtapa/EtapaGrupos")]
        [AuthorizationFilter]
        public async Task<CfgEtapaGruposDC> EditEtapaGrupos(CfgEtapaGruposDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    return await CfgEtapaAd.Instance.UpdateEtapaGrupos(model, UserName);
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