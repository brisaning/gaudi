using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/Departamento")]
    public class ApiDepartamentoController : MasterApi
    {
        [HttpGet]
        public async Task<List<TrDepartamentoDC>> GetList()
        {
            try
            {
                return await TrDepartamentoAd.Instance.GetList();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                await ThrowExceptionAsync("No se pudo completar la operación",ex);
            }

            return null;
        }
        [HttpGet]
        [Route("Api/Departamento/{id}")]
        [AuthorizationFilter]
        public async Task<TrDepartamentoDC> GetById(int id)
        {
            try
            {
                return await TrDepartamentoAd.Instance.GetById(id);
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
