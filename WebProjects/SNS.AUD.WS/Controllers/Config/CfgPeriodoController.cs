using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgPeriodoController : MasterController
    {
        // GET: CfgPeriodo
        public ActionResult Index()
        {
            return PartialView();
        }

        public async Task<ActionResult> CfgPeriodoGrid()
        {
            return PartialView("_CfgPeriodoGrid", await CfgPeriodoAd.Instance.GetList());
        }
        //public async Task<ActionResult> CfgPeriodoGrid(Guid? id)
        //{
        //    if (id.HasValue)
        //        return PartialView("_CfgPeriodoGrid", await CfgPeriodoAd.Instance.GetById(id.Value));
        //    else
        //        return PartialView("_CfgPeriodoGrid", new List<CfgPeriodoDC>());
        //}
        public ActionResult Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgPeriodo/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            int actual = DateTime.Now.Year;
            List<int> years = new List<int>();
            for (int i = (actual - 3); i < actual; i++)
            {
                years.Add(i);
            }

            ViewBag.years = years;
            return PartialView();
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgPeriodo/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            int actual = DateTime.Now.Year;
            List<int> years = new List<int>();
            for (int i = (actual - 3); i < actual; i++)
            {
                years.Add(i);
            }

            ViewBag.years = years;
            return PartialView(await CfgPeriodoAd.Instance.GetById(id));
        }
    }
}