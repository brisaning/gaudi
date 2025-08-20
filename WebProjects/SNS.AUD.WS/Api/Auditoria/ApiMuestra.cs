using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Threading.Tasks;
using System.Web.Http;

namespace SNS.AUD.WS.Api
{
    [Route("Api/Muestra")]
    public class ApiMuestraController : MasterApi
    {
        [HttpPost]
        [Route("Api/Muestra/Add/")]
        [AuthorizationFilter]
        public async Task<MuestraDC> Add(MuestraDC model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string Path = System.Web.Hosting.HostingEnvironment.MapPath("~");
                    await MuestraAd.Instance.Add(model, Path, UserName);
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
    }
}
