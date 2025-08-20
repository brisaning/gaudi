using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/TipoVigilado")]
    public class ApiTipoVigiladoController : MasterApi
    {
        [HttpGet]
        public async Task<List<TrTipoVigiladoDC>> GetList()
        {
            try
            {
                return await TrTipoVigiladoAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/TipoVigilado/{id}")]
        [AuthorizationFilter]
        public async Task<TrTipoVigiladoDC> GetById(Guid id)
        {
            try
            {
                return await TrTipoVigiladoAd.Instance.GetById(id);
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
