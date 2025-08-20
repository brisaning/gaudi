using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgCancelarAuditoriaController: MasterController
    {

        public ActionResult Index()
        {
              return PartialView();
        }

        public ActionResult CfgAuditoriaSnsGrid()
        {
            List<AuditoriaSnsDC> result = new List<AuditoriaSnsDC>();
            return PartialView("_CfgAuditoriaSnsGrid", CfgCancelarAuditoriasAd.Instance.GetList());
        }
       public ActionResult Cancel(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgCancelarAuditoria/Save/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView("Cancel", CfgCancelarAuditoriasAd.Instance.GetById(id));

        }
       
    }
}