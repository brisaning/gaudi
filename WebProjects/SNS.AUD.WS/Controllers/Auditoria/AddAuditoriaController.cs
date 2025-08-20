using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Enums;
using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using SNS.Utils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class AddAuditoriaController : MasterController
    {
        public async Task<ActionResult> Index()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Auditoria/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.munApiUrl = GetApiUrl("Api/Municipio/List/");
            ViewBag.munApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.Vigilado = UserVigilado;
            //ViewBag.RangoInicio = (new DateTime(DateTime.Now.Year - 1, 1, 1));
            //ViewBag.RangoFin = DateTime.Now;
            List<TrSubTipoVigiladoDC> trSubs = TrSubTipoVigiladoAd.Instance.GetListByVigiladoId(UserVigilado.VigiladoId);
            ViewBag.TiposAuditoria = trSubs;
            ViewBag.Periodos = EnumHelper.GetEnumList<EPeriodicidad>();


            List<CfgPeriodoDC> Periodos = await CfgPeriodoAd.Instance.GetList();
            CfgPeriodoDC Periodo= Periodos.Where(x => x.Activo == true).FirstOrDefault();
            ViewBag.Periodo = Periodo.Codigo;
            ViewBag.Periodicidad = Periodo.Periodicidad;


            GnVigiladoDC Auditor = await GnVigiladoAd.Instance.GetById(UserVigilado.VigiladoId);
            TrMunicipioDC m = await TrMunicipioAd.Instance.GetById(Auditor.IdTrMunicipio);
            ViewBag.Departamentos = await TrDepartamentoAd.Instance.GetList();
            ViewBag.Municipios = await TrMunicipioAd.Instance.GetList(m.IdTRDepartamento);

            return PartialView(new AuditoriaDC()
            {
                IdAuditor = UserVigilado.VigiladoId,
                IdTipoAuditoria = trSubs.FirstOrDefault().Id,
                IdDepartamento = m.IdTRDepartamento,
                IdMunicipio = m.Id,
                FechaInicio = Periodo.FechaInicialCorte,
                FechaFin = Periodo.FechaFinalCorte,
                Periodo = (int)Periodo.Periodicidad
            });

            //return PartialView(new AuditoriaDC()
            //{
            //    IdAuditor = UserVigilado.VigiladoId,
            //    IdTipoAuditoria = trSubs.FirstOrDefault().Id,
            //    IdDepartamento = m.IdTRDepartamento,
            //    IdMunicipio = m.Id,
            //    FechaInicio = DateTime.Now.AddYears(-1)
            //});
        }

        public ActionResult EAuditadasGrid(Guid id)
        {
            return PartialView("_EAuditadasGrid", EntidadAuditoraAd.Instance.GetEntidadesAuditadasList(id, Username));
        }

    }
}
