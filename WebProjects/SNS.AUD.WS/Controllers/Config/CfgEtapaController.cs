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
    public class CfgEtapaController : MasterController
    {
        // GET: CfgEtapa
        public ActionResult Index()
        {
            return PartialView();
        }

        public async Task<ActionResult> CfgEtapaGrid()
        {
            List<CfgEtapaDC> results = await CfgEtapaAd.Instance.GetList();
            return PartialView("_CfgEtapaGrid", await CfgEtapaAd.Instance.GetList());
        }

        public async Task<ActionResult> Add()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgEtapa/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            
            List<CfgPeriodoDC> Periodos = await CfgPeriodoAd.Instance.GetListActivo();
            CfgPeriodoDC Periodo = Periodos.FirstOrDefault();
            ViewBag.Periodo = Periodo;
            ViewBag.IDPeriodo = Periodo.Id;
            ViewBag.PeriodoNombre = Periodo.Nombre;

            return PartialView();
        }

        public async Task<ActionResult> Edit(Guid id)
        {

            ViewBag.ApiUrl = GetApiUrl("/Api/CfgEtapa/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            CfgEtapaDC etapa = await CfgEtapaAd.Instance.GetById(id);
            if (etapa != null)
            {
                CfgPeriodoDC Periodo = await CfgPeriodoAd.Instance.GetById(etapa.IdCfgPeriodo);
                ViewBag.PeriodoNombre = Periodo.Nombre;
            }
            else
            {
                ViewBag.PeriodoNombre = "";
             }    

            return PartialView(etapa);            
        }

        public async Task<ActionResult> CfgEtapaTipoAuditoriaGrid(Guid id)
        {
            List<CfgEtapaTipoAuditoriaDC> results = await CfgEtapaAd.Instance.GetEtapaTipoAuditoriaByIdCfgEtapa(id);
            return PartialView("_CfgEtapaTipoAuditoriaGrid", results);
        }

        public ActionResult TipoAuditorias(Guid id)
        {
            //ViewBag.ApiUrl = GetApiUrl("Api/CfgEtapaTipoAud/Edit");
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgEtapa/TipoAuditoria");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.IdCfgEtapa = id;
            return PartialView();
        }

        public async Task<ActionResult> CfgEtapaGruposGrid(Guid id)
        {
            List<CfgEtapaGruposDC> results = await CfgEtapaAd.Instance.GetEtapaGruposByIdCfgEtapa(id);
            return PartialView("_CfgEtapaGruposGrid", results);
        }

        public ActionResult EtapaGrupos(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/CfgEtapa/EtapaGrupos");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.IdCfgEtapa = id;
            return PartialView();
        }
        //public async Task<ActionResult> GetTipoAuditoria(Guid idEtapa)
        //{

        //    ViewBag.ApiUrl = GetApiUrl("/Api/CfgEtapa/GetTipoAuditoria/");
        //    ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);

        //    //List<CfgPeriodoDC> Periodos = await CfgPeriodoAd.Instance.GetListActivo();
        //    //CfgPeriodoDC Periodo = Periodos.FirstOrDefault();
        //    //ViewBag.Periodo = Periodo;
        //    //ViewBag.IDPeriodo = Periodo.Id;
        //    //ViewBag.PeriodoNombre = Periodo.Nombre;

        //    return PartialView(await CfgEtapaAd.Instance.GetEtapaTipoAuditoriaByIdCfgEtapa(idEtapa));
        //}
    }
}