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
    public class CfgCierreAuditoriaController: MasterController
    {

        public ActionResult Index()
        {
              return PartialView();
        }

        public ActionResult CfgAuditoriaCierreSnsGrid()
        {
            List<AuditoriaCierreSnsDC> result = new List<AuditoriaCierreSnsDC>();
            return PartialView("_CfgAuditoriaCierreSnsGrid", CfgCierreAuditoriasAd.Instance.GetList());
        }
       public ActionResult Cancel(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgCierreAuditoria/Save/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView("Cancel", CfgCierreAuditoriasAd.Instance.GetById(id));

        }
       
    }
}