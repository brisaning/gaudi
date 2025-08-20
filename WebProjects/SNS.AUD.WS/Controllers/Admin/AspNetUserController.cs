using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using SNS.SSO.BLL.Adapters;
using SNS.SSO.BLL.DataContracts;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class AspNetUserController : MasterController
    {
        private string callBackUrl { get { return string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Action("ConfirmEmail", "Account", new { userId = "[userId]", code = "[code]" })); } }
        public ActionResult Index()
        {
            return PartialView();
        }
        public async Task<ActionResult> AspNetUserGrid()
        {
            ViewBag.callBackUrl = callBackUrl;
            return PartialView("_AspNetUserGrid", await AspNetUserAd.Instance.GetList());
        }
        public ActionResult Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/AspNetUser/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(new RegistryDC() { CallBackUrl = callBackUrl });
        }
        public async Task<ActionResult> Edit(string id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/AspNetUser/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await AspNetUserAd.Instance.GetById(id));
        }
        public ActionResult Roles(string id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/AspNetUser/Rol/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.UserId = id;
            return PartialView();
        }

        public ActionResult RolesGrid(string id)
        {
            return PartialView("_RolesGrid", AspNetUserAd.Instance.GetRoles(id));
        }

        public async Task<ActionResult> VerifyEmail(string id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/AspNetUser/VerifyEmail/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.CallBackUrl = callBackUrl;
            return PartialView(await AspNetUserAd.Instance.GetById(id));
        }

        public async Task<ActionResult> Vigilados(string id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/AspNetUser/Vigilado/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(GnVigiladoAd.Instance.GetUserVigiladoById(id) ?? new UserVigiladoDC { UserId = id });
        }

        public async Task<ActionResult> VigiladosGrid(string nit, string razonSocial)
        {
            if (string.IsNullOrEmpty(nit) && string.IsNullOrEmpty(razonSocial))
                return PartialView("_VigiladosGrid", new List<GnVigiladoDC>());

            return PartialView("_VigiladosGrid", await GnVigiladoAd.Instance.GetList(nit, razonSocial));
        }
    }
}
