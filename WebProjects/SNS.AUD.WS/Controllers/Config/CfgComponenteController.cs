using SNS.AUD.BLL.Adapters;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgComponenteController : MasterController
    {
        public ActionResult Index()
        {
            return PartialView();
        }

        public async Task<ActionResult> CfgComponenteGrid()
        {
            return PartialView("_CfgComponenteGrid", await CfgComponenteAd.Instance.GetList());
        }
        public ActionResult Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgComponente/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView();
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgComponente/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await CfgComponenteAd.Instance.GetById(id));
        }
    }
}
