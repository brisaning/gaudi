using SNS.AUD.BLL.Adapters;
using SNS.AUD.BLL.DataContracts;
using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class CfgPlantillaController : MasterController
    {
        public async Task<ActionResult> Details(Guid id)
        {
            return PartialView(await CfgConjuntoDatosAd.Instance.GetById(id));
        }
        public async Task<ActionResult> CfgPlantillaGrid(Guid id)
        {
            ViewBag.Columns = await CfgColumnaAd.Instance.GetList(id);
            return PartialView("_CfgPlantillaGrid", await CfgPlantillaAd.Instance.GetGrid(id));
        }
        public async Task<ActionResult> Add(Guid id)
        {
            GnVigiladoDC v = await GnVigiladoAd.Instance.GetById(UserVigilado.VigiladoId);

            ViewBag.ApiUrl = GetApiUrl("/Api/CfgPlantilla/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.ValUrl = GetApiUrl("/Api/CfgPlantilla/Validate/");
            ViewBag.ValToken = GetToken(ViewBag.ValUrl);
            ViewBag.munApiUrl = GetApiUrl("Api/Municipio/List/");
            ViewBag.munApiToken = GetToken(ViewBag.ApiUrl);

            RegistroXML model = await CfgPlantillaAd.Instance.GetEmpyRegistroXML(id);
            foreach (ColumnaXML col in model.Columnas.Where(p => p.Tipo == BLL.Enums.ETipoDato.Municipio))
            {
                byte idDpto = byte.Parse(v.IdTrMunicipio.ToString().Substring(0, 2));
                ViewData["Dpto" + col.Orden] = new SelectList(await TrDepartamentoAd.Instance.GetList(), "Id", "Nombre", idDpto);
                ViewData["Mun" + col.Orden] = new SelectList(await TrMunicipioAd.Instance.GetList(idDpto), "Id", "Nombre", v.IdTrMunicipio);
                col.Valor = v.IdTrMunicipio.ToString();
            }

            return PartialView(model);
        }
        public async Task<ActionResult> Edit(Guid id)
        {
            GnVigiladoDC v = await GnVigiladoAd.Instance.GetById(UserVigilado.VigiladoId);

            ViewBag.ApiUrl = GetApiUrl("/Api/CfgPlantilla/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.ValUrl = GetApiUrl("/Api/CfgPlantilla/Validate/");
            ViewBag.ValToken = GetToken(ViewBag.ValUrl);
            ViewBag.munApiUrl = GetApiUrl("Api/Municipio/List/");
            ViewBag.munApiToken = GetToken(ViewBag.ApiUrl);
            RegistroXML model = await CfgPlantillaAd.Instance.GetRegistroXML(id);

            foreach (ColumnaXML col in model.Columnas.Where(p => p.Tipo == BLL.Enums.ETipoDato.Municipio))
            {
                byte idDpto = 0;
                int idMun = 0;
                if (string.IsNullOrEmpty(col.Valor))
                {
                    idDpto = byte.Parse(v.IdTrMunicipio.ToString().Substring(0, 2));
                    idMun = v.IdTrMunicipio;
                }
                else
                {
                    idDpto = byte.Parse(col.Valor.Substring(0, 2));
                    idMun = int.Parse(col.Valor);
                }

                ViewData["Dpto" + col.Orden] = new SelectList(await TrDepartamentoAd.Instance.GetList(), "Id", "Nombre", idDpto);
                ViewData["Mun" + col.Orden] = new SelectList(await TrMunicipioAd.Instance.GetList(idDpto), "Id", "Nombre", idMun);
            }

            return PartialView(model);
        }
    }
}

