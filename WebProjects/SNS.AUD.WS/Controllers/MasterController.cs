using log4net;
using Microsoft.AspNet.Identity;
using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using SNS.SSO.BLL;
using System;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    public class MasterController : Controller
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(MasterController));
        protected string Username { get { return !User.Identity.IsAuthenticated ? "Anonimo" : User.Identity.GetUserName(); } }
        protected UserVigiladoDC UserVigilado
        {
            get
            {
                if (!User.Identity.IsAuthenticated)
                    return null;

                if (Session["Vigilado"] == null)
                    Session["Vigilado"] = GnVigiladoAd.Instance.GetUserVigiladoById(User.Identity.GetUserId());

                return (UserVigiladoDC)Session["Vigilado"];
            }
        }

        protected string GetApiUrl(string apiUrl)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(apiUrl));
        }

        protected string GetToken(string resource)
        {
            return Tokenizer.GetToken(User.Identity.GetUserId(), User.Identity.GetUserName(), resource);
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Request.RequestType.ToUpper() == "GET")
            {
                if (filterContext.Controller.GetType().Name == "AccountController" || filterContext.Controller.GetType().Name == "SoporteController"
                    || filterContext.Controller.GetType().Name == "MuestraController" || filterContext.Controller.GetType().Name == "AuditoriaController" 
                    || filterContext.Controller.GetType().Name == "VerificacionController")
                    return;

                if (!Request.IsAjaxRequest() && Request.Url.AbsolutePath != "/")
                {
                    filterContext.Result = new RedirectResult("/");
                    return;
                }
            }
        }

    }
}