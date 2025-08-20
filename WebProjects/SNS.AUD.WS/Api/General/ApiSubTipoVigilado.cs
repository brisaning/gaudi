using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/SubTipoVigilado")]
    public class ApiSubTipoVigiladoController : MasterApi
    {
        [HttpGet]
        public async Task<List<TrSubTipoVigiladoDC>> GetList()
        {
            try
            {
                return await TrSubTipoVigiladoAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/SubTipoVigilado/List/{id}")]
        public async Task<List<TrSubTipoVigiladoDC>> GetList(Guid id)
        {
            try
            {
                return await TrSubTipoVigiladoAd.Instance.GetList(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/SubTipoVigilado/{id}")]
        [AuthorizationFilter]
        public async Task<TrSubTipoVigiladoDC> GetById(Guid id)
        {
            try
            {
                return await TrSubTipoVigiladoAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
    }
}
