using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/Municipio")]
    public class ApiMunicipioController : MasterApi
    {
        [HttpGet]
        public async Task<List<TrMunicipioDC>> GetList()
        {
            try
            {
                return await TrMunicipioAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/Municipio/List/{id}")]
        public async Task<List<TrMunicipioDC>> GetList(int id)
        {
            try
            {
                return await TrMunicipioAd.Instance.GetList(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/Municipio/{id}")]
        [AuthorizationFilter]
        public async Task<TrMunicipioDC> GetById(int id)
        {
            try
            {
                return await TrMunicipioAd.Instance.GetById(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación", ex);
            }

            return null;
        }
    }
}
