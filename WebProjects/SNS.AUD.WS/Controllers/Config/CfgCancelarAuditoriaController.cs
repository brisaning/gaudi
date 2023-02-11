using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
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
            result = CfgCancelarAuditoriasAd.Instance.GetList();
            return PartialView("_CfgAuditoriaSnsGrid", CfgCancelarAuditoriasAd.Instance.GetList());
        }
    }
}