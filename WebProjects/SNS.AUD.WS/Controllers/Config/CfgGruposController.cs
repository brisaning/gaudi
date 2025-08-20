using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgGruposController : MasterController
    {
        // GET: CfgGrupos
        public ActionResult Index()
        {
            return PartialView();
        }

        public async Task<ActionResult> CfgGruposGrid()
        {
            return PartialView("_CfgGruposGrid", await CfgGruposAd.Instance.GetList());
        }
        public ActionResult Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgGrupos/Add/");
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
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgGrupos/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            //int actual = DateTime.Now.Year;
            //List<int> years = new List<int>();
            //for (int i = (actual - 3); i < actual; i++)
            //{
            //    years.Add(i);
            //}

            //ViewBag.years = years;
            return PartialView(await CfgGruposAd.Instance.GetById(id));
        }
        public async Task<ActionResult> CfgGruposDeptosGrid(Guid id)
        {
            List<CfgGruposDeptosDC> results = await CfgGruposDeptosAd.Instance.GetGruposDeptosByIdCfgGrupos(id);
            return PartialView("_CfgGruposDeptosGrid", results);
        }

        public ActionResult GruposDeptos(Guid id)
        {
            //ViewBag.ApiUrl = GetApiUrl("Api/CfgEtapaTipoAud/Edit");
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgGrupos/GruposDeptos");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.IdCfgGrupo = id;
            return PartialView();
        }

    }
}