using AutoMapper;
using log4net;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Enums;
using SNS.AUD.DAL.Model;
using SNS.RVCC.BLL.Adapters;
using SNS.RVCC.BLL.DataContracts;
using SNS.Utils;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.Adapters
{
    public class CfgPlantillaAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgPlantillaAd));
        protected static CfgPlantillaAd objControl = null;
        protected static IMapper Map = null;
        public CfgPlantillaAd()
        {
            MapperConfiguration CfgPlantillaConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgPlantilla, CfgPlantillaDC>());
            Map = CfgPlantillaConfig.CreateMapper();
        }
        public static CfgPlantillaAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgPlantillaAd();
                return objControl;
            }
        }
        public async Task<List<CfgPlantillaDC>> GetList()
        {
            try
            {
                List<CfgPlantilla> result = new List<CfgPlantilla>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgPlantilla.ToListAsync();
                }

                List<CfgPlantillaDC> retValue = new List<CfgPlantillaDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgPlantilla, CfgPlantillaDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CfgPlantillaDC>> GetList(Guid id)
        {
            try
            {
                List<CfgPlantilla> result = new List<CfgPlantilla>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgPlantilla.Where(p => p.IdCfgConjuntoDatos == id).OrderBy(p => p.Orden).ToListAsync();
                }

                List<CfgPlantillaDC> retValue = new List<CfgPlantillaDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgPlantilla, CfgPlantillaDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgPlantillaDC> GetById(Guid id)
        {
            try
            {
                CfgPlantilla result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgPlantilla.FindAsync(id);
                }
                return Map.Map<CfgPlantilla, CfgPlantillaDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgPlantillaDC> Add(RegistroXML model, string username)
        {
            try
            {
                CfgPlantilla toAdd = new CfgPlantilla()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdCfgConjuntoDatos = model.IdConjuntoDatos,
                    Orden = model.Orden,
                    RegistroXML = Serializer.SerializeToXml(model),
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgPlantilla.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgPlantilla, CfgPlantillaDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgPlantillaDC> Update(RegistroXML model, string username)
        {
            try
            {
                CfgPlantilla toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgPlantilla.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Orden = model.Orden;
                    toUpdate.RegistroXML = Serializer.SerializeToXml(model);
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgPlantilla, CfgPlantillaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<RegistroXML> GetEmpyRegistroXML(Guid id)
        {
            try
            {
                RegistroXML retValue = new RegistroXML() { IdConjuntoDatos = id };
                retValue.Columnas = new List<ColumnaXML>();

                List<CfgColumnaDC> columnaDCs = await CfgColumnaAd.Instance.GetList(id);

                foreach (CfgColumnaDC c in columnaDCs)
                {
                    ColumnaXML row = new ColumnaXML()
                    {
                        Id = c.Id,
                        Nombre = c.Nombre,
                        Ayuda = c.Ayuda,
                        Orden = c.Orden,
                        ReadOnly = false,
                        Editable = false,
                        Tipo = c.ETipoDato,
                        Valor = "",
                        Valores = new List<string>()
                    };
                    if (c.ETipoDato == Enums.ETipoDato.Lista || c.ETipoDato == Enums.ETipoDato.MultiLista)
                    {
                        row.Valores = await CfgValorTipoAd.Instance.GetStringList(c.IdCfgTipoDato);
                        row.Valor = row.Valores.FirstOrDefault();
                    }

                    retValue.Columnas.Add(row);
                }

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<RegistroXML> GetRegistroXML(Guid id)
        {
            try
            {
                CfgPlantillaDC model = await GetById(id);

                RegistroXML retValue = Serializer.DeserializeXml<RegistroXML>(model.RegistroXML);
                retValue.Id = model.Id;
                retValue.IdConjuntoDatos = model.IdCfgConjuntoDatos;
                retValue.Activo = model.Activo;
                List<CfgColumnaDC> columnaDCs = await CfgColumnaAd.Instance.GetList(model.IdCfgConjuntoDatos);

                foreach (ColumnaXML c in retValue.Columnas)
                {
                    CfgColumnaDC config = columnaDCs.Find(p => p.Id == c.Id);
                    c.Nombre = config.Nombre;
                    c.Ayuda = config.Ayuda;
                    c.Tipo = config.ETipoDato;
                    c.Editable = false;
                    c.Valores = new List<string>();

                    if (config.ETipoDato == Enums.ETipoDato.Lista || config.ETipoDato == Enums.ETipoDato.MultiLista)
                    {
                        c.Valores = await CfgValorTipoAd.Instance.GetStringList(config.IdCfgTipoDato);
                    }
                }

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        private List<TrMunicipioDC> municipios;
        public async Task<List<RegistroGrid>> GetGrid(Guid id)
        {
            try
            {
                List<CfgPlantillaDC> model = await GetList(id);
                List<CfgColumnaDC> Columnas = await CfgColumnaAd.Instance.GetList(id);
                List<RegistroXML> registrosXML = new List<RegistroXML>();
                if (municipios == null)
                    municipios = await TrMunicipioAd.Instance.GetList();

                model.ForEach(p =>
                {
                    RegistroXML m = Serializer.DeserializeXml<RegistroXML>(p.RegistroXML);
                    m.Id = p.Id;
                    registrosXML.Add(m);
                });

                List<RegistroGrid> retValue = new List<RegistroGrid>();

                foreach (RegistroXML r in registrosXML)
                {
                    RegistroGrid rg = new RegistroGrid();
                    rg.Id = r.Id;
                    foreach (ColumnaXML c in r.Columnas)
                    {
                        CfgColumnaDC col = Columnas.FirstOrDefault(p => p.Id == c.Id);

                        switch (c.Orden)
                        {
                            case 1:
                                rg.Col1 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 2:
                                rg.Col2 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 3:
                                rg.Col3 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 4:
                                rg.Col4 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 5:
                                rg.Col5 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 6:
                                rg.Col6 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 7:
                                rg.Col7 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 8:
                                rg.Col8 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 9:
                                rg.Col9 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 10:
                                rg.Col10 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 11:
                                rg.Col11 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 12:
                                rg.Col12 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 13:
                                rg.Col13 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 14:
                                rg.Col14 = SetValor(c.Valor, col.ETipoDato);
                                break;
                            case 15:
                                rg.Col15 = SetValor(c.Valor, col.ETipoDato);
                                break;
                        }
                    }
                    retValue.Add(rg);
                }

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public object SetValor(string value, ETipoDato type)
        {
            switch (type)
            {
                case ETipoDato.Fecha:
                    DateTime? dt = null;
                    if (string.IsNullOrEmpty(value))
                        return dt;
                    return DateTime.ParseExact(value, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                case ETipoDato.FechaHora:
                    DateTime? fh = null;
                    if (string.IsNullOrEmpty(value))
                        return fh;
                    return DateTime.ParseExact(value, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                case ETipoDato.Formula:
                case ETipoDato.Numero:
                    int? i = null;
                    if (string.IsNullOrEmpty(value))
                        return i;
                    return int.Parse(value);
                case ETipoDato.Municipio:
                    if (!string.IsNullOrEmpty(value))
                    {
                        TrMunicipioDC m = municipios.FirstOrDefault(p => p.Id == int.Parse(value));
                        if (m != null)
                            return m.Nombre;
                    }
                    return "";
                default:
                    return value;
            }
        }

        public async Task<RegistroXML> Validate(RegistroXML model, string username)
        {
            try
            {
                List<CfgValidacionDC> Val = await CfgValidacionAd.Instance.GetList(model.IdConjuntoDatos);
                List<CfgColumnaDC> Columnas = await CfgColumnaAd.Instance.GetList(model.IdConjuntoDatos);
                Dictionary<string, CMToken> Params = new Dictionary<string, CMToken>();

                Params.Add("FechaInicio", new CMToken(ECMTokenType.DATE, (new DateTime(DateTime.Now.Year, 1, 1)).ToString("dd/MM/yyyy"), ECMDataType.DATE, 0, "dd/MM/yyyy"));
                Params.Add("FechaFin", new CMToken(ECMTokenType.DATE, DateTime.Now.ToString("dd/MM/yyyy"), ECMDataType.DATE, 0, "dd/MM/yyyy"));

                foreach (ColumnaXML c in model.Columnas)
                {
                    CfgColumnaDC col = Columnas.FirstOrDefault(p => p.Id == c.Id);

                    switch (col.ETipoDato)
                    {
                        case Enums.ETipoDato.Fecha:
                            Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.DATE, c.Valor, ECMDataType.DATE, 0, "dd/MM/yyyy"));
                            break;
                        case Enums.ETipoDato.FechaHora:
                            Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.DATETIME, c.Valor, ECMDataType.DATETIME, 0, "dd/MM/yyyy HH:mm"));
                            break;
                        case Enums.ETipoDato.Numero:
                            Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.NUMBER, c.Valor, ECMDataType.DECIMAL, 0, "N2"));
                            break;
                        case Enums.ETipoDato.Lista:
                        case Enums.ETipoDato.MultiLista:
                        case Enums.ETipoDato.TextBox:
                        case Enums.ETipoDato.Texto:
                            Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.STRING, c.Valor, ECMDataType.STRING, 0, ""));
                            break;
                        case Enums.ETipoDato.Formula:
                            try
                            {
                                CMToken result = await UtilsAd.Instance.RunParser(col.Formula, Params);
                                c.Valor = result.text;
                                Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.NUMBER, c.Valor, ECMDataType.DECIMAL, 0, ""));
                            }
                            catch (Exception e)
                            {
                                log.Error(e);
                                c.Valor = "";
                            }
                            break;
                    }
                }

                foreach (CfgValidacionDC v in Val)
                {
                    ColumnaXML col = model.Columnas.FirstOrDefault(p => p.Id == v.IdCfgColDestino);
                    CMToken result = await UtilsAd.Instance.RunParser(v.Formula, Params);
                    if (result.type == ECMTokenType.BOOLEAN && result.text.ToUpper() == "TRUE")
                    {
                        col.ReadOnly = true;
                        col.Valor = v.Valor;
                    }
                    else
                    {
                        col.ReadOnly = false;
                        col.Valor = "";
                    }
                }

                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
