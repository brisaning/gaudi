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
    public class ConjuntoDatosAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(ConjuntoDatosAd));
        protected static ConjuntoDatosAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper EvalMap = null;
        public ConjuntoDatosAd()
        {
            MapperConfiguration ConjuntoDatosConfig = new MapperConfiguration(cfg => cfg.CreateMap<ConjuntoDatos, ConjuntoDatosDC>());
            Map = ConjuntoDatosConfig.CreateMapper();
            MapperConfiguration EvalConjuntoDatosConfig = new MapperConfiguration(cfg => cfg.CreateMap<EvalConjunto, EvalConjuntoDC>());
            EvalMap = EvalConjuntoDatosConfig.CreateMapper();
        }
      
        public static ConjuntoDatosAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new ConjuntoDatosAd();
                return objControl;
            }
        }
        public async Task<List<ConjuntoDatosDC>> GetList()
        {
            try
            {
                List<ConjuntoDatos> result = new List<ConjuntoDatos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.ConjuntoDatos.ToListAsync();
                }

                List<ConjuntoDatosDC> retValue = new List<ConjuntoDatosDC>();
                result.ForEach(p => retValue.Add(Map.Map<ConjuntoDatos, ConjuntoDatosDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<ConjuntoDatosDC>> GetList(Guid idCriterio)
        {
            try
            {
                List<ConjuntoDatos> result = new List<ConjuntoDatos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.ConjuntoDatos.Where(p => p.IdCriterio == idCriterio).OrderBy(p => p.Orden).ToListAsync();
                }

                List<ConjuntoDatosDC> retValue = new List<ConjuntoDatosDC>();
                result.ForEach(p => retValue.Add(Map.Map<ConjuntoDatos, ConjuntoDatosDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ConjuntoDatosDC> GetById(Guid id)
        {
            try
            {
                ConjuntoDatos result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.ConjuntoDatos.FindAsync(id);
                }
                return Map.Map<ConjuntoDatos, ConjuntoDatosDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ConjuntoDatosDC> UpdateState(ConjuntoDatosDC model, string username)
        {
            try
            {
                
                ConjuntoDatosDC cd = await ConjuntoDatosAd.Instance.GetById(model.Id);
                CriterioDC criterio = await CriterioAd.Instance.GetById(cd.IdCriterio);
                AuditoriaDC audi = await AuditoriaAd.Instance.GetByConjuntoDatosId(model.Id);

                if (audi.EEstado == EEstadoAuditoria.Desarrollo && model.EEstado == EEstadoConjuntoDatos.Finalizado )
                    throw new InvalidOperationException("Actualización no permitida");
                //Flujos Permitidos
                //Inicio - Ajuste para cuando la auditoria esta cancelada o finalizada o finalizadaSNS - JLR
                if (audi.EEstado == EEstadoAuditoria.Cancelada || audi.EEstado == EEstadoAuditoria.Finalizada || audi.EEstado == EEstadoAuditoria.CerradaIncumpleD
                    || audi.EEstado == EEstadoAuditoria.CerradaIncumpleV || audi.EEstado == EEstadoAuditoria.CerradaIncumpleC || audi.EEstado == EEstadoAuditoria.CerradaIncumpleCC)
                    throw new InvalidOperationException("Actualización no permitida, Auditoria en estado bloqueante");
                //Fin - Ajuste JLR
                //if (cd.EEstado == model.EEstado)
                //    throw new InvalidOperationException("Actualización no permitida");

           //     if (criterio.EEstado == EEstadoCriterio.Verificacion && model.EEstado != EEstadoConjuntoDatos.Finalizado && model.EEstado != EEstadoConjuntoDatos.Correccion)
           //         throw new InvalidOperationException("Actualización no permitida");

                if (audi.EEstado==EEstadoAuditoria.Desarrollo && criterio.EEstado == EEstadoCriterio.Verificacion && model.EEstado != EEstadoConjuntoDatos.Verificacion )
                    throw new InvalidOperationException("Actualización no permitida");

                if (audi.EEstado == EEstadoAuditoria.Verificacion && criterio.EEstado == EEstadoCriterio.Verificacion && cd.UsuarioReg == username)
                    throw new InvalidOperationException("Actualización no permitida");
                if (audi.EEstado == EEstadoAuditoria.Finalizada)
                    throw new InvalidOperationException("Actualización no permitida");
                //Ajuste para NO poder modificar el estado de un CD si esta finalizado
                if (criterio.EEstado == EEstadoCriterio.Finalizado)
                    throw new InvalidOperationException("Actualización no permitida");
                if (cd.EEstado == EEstadoConjuntoDatos.Finalizado)
                    throw new InvalidOperationException("Actualización no permitida");

                if (!cd.Muestra)
                {
                    if ((cd.EEstado == EEstadoConjuntoDatos.Desarrollo || cd.EEstado == EEstadoConjuntoDatos.Correccion) && model.EEstado != EEstadoConjuntoDatos.Verificacion)
                        throw new InvalidOperationException("Actualización no permitida");
                }
                if (!cd.Muestra)
                {
                    if (((cd.EEstado == EEstadoConjuntoDatos.Finalizado || cd.EEstado == EEstadoConjuntoDatos.Correccion) && model.EEstado == EEstadoConjuntoDatos.Finalizado))
                        throw new InvalidOperationException("Actualización no permitida");
                }
                else
                {
                    if ((cd.EEstado == EEstadoConjuntoDatos.Finalizado || cd.EEstado == EEstadoConjuntoDatos.Muestreo || cd.EEstado == EEstadoConjuntoDatos.Correccion) && model.EEstado != EEstadoConjuntoDatos.Verificacion)
                        throw new InvalidOperationException("Actualización no permitida");
                }
               

                if ((cd.EEstado == EEstadoConjuntoDatos.Desarrollo || cd.EEstado == EEstadoConjuntoDatos.Correccion) && !cd.Muestra)
                    await EvalConjuntoDatos(cd, username);

                if ((cd.EEstado == EEstadoConjuntoDatos.Muestreo || cd.EEstado == EEstadoConjuntoDatos.Correccion) && cd.Muestra)
                    await EvalConjuntoDatos(cd, username);

                //if ((cd.EEstado == EEstadoConjuntoDatos.Verificacion|| cd.EEstado == EEstadoConjuntoDatos.Correccion) && cd.Muestra)
                //    await EvalConjuntoDatos(cd, username);

                using (AUDEntities db = new AUDEntities())
                {
                    ConjuntoDatos toUpdate = await db.ConjuntoDatos.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Estado = model.Estado;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<EvalConjuntoDC>> EvalConjuntoDatos(ConjuntoDatosDC model, string username)
        {
            try
            {

                bool NoAPlicaCjtoNull = false;
                //Flujos Permitidos
                //Inicio - Ajuste para cuando la auditoria esta cancelada JLR
                AuditoriaDC audi = await AuditoriaAd.Instance.GetByConjuntoDatosId(model.Id);

                if (audi.EEstado == EEstadoAuditoria.Cancelada)
                    throw new InvalidOperationException("Actualización no permitida, Auditoria Cancelada");
                //Fin - Ajuste JLR

                if (model.EEstado != EEstadoConjuntoDatos.Desarrollo && model.EEstado != EEstadoConjuntoDatos.Correccion && model.EEstado != Enums.EEstadoConjuntoDatos.Muestreo)
                {
                    throw new InvalidOperationException("Operación no permitida");
                }

                List<ColumnaDC> Columnas = await ColumnaAd.Instance.GetList(model.Id);
                List<RegistroXML> registros = await GetListRegistroXML(model.Id);
                List<EvalConjuntoDC> retValue = new List<EvalConjuntoDC>();
                List<RegistroDC> registro = await RegistroAd.Instance.GetList(model.Id);
                if (registro.FirstOrDefault() != null && registro.FirstOrDefault().Noaplica)
                {
                    NoAPlicaCjtoNull = true;
                }


                using (AUDEntities db = new AUDEntities())
                    {
                        //Tipo de datos que se evaluan Cumple/No Cumple y Cumple/No Aplica
                        List<Guid> TipoDato = new List<Guid>() { new Guid("0DB051F7-DB5D-4213-8F9D-41C79D2C36CC"),
                        new Guid("02BE90CF-BF31-4826-ADA3-EB95072B7B4C"),
                        new Guid("D77AD9A8-5635-4644-B762-D9C039D2304B") };

                        foreach (ColumnaDC col in Columnas.Where(p => TipoDato.Contains(p.IdCfgTipoDato)))
                        {
                            if (NoAPlicaCjtoNull)
                            {
                                EvalConjunto CurrentNA = new EvalConjunto()
                                {
                                    IdConjuntoDatos = model.Id,
                                    IdColumna = col.Id,
                                    Cumple = 1,
                                    NoCumple = 0,
                                    UsuarioReg = username,
                                    FechaReg = DateTime.Now,
                                    UsuarioMod = username,
                                    FechaMod = DateTime.Now
                                };

                                retValue.Add(await UpdateEvalConjuntoDC(CurrentNA, username));
                                break;
                            }
                            else
                            {

                                EvalConjunto Current = new EvalConjunto()
                                {
                                    IdConjuntoDatos = model.Id,
                                    IdColumna = col.Id,
                                    Cumple = 0,
                                    NoCumple = 0,
                                    UsuarioReg = username,
                                    FechaReg = DateTime.Now,
                                    UsuarioMod = username,
                                    FechaMod = DateTime.Now
                                };

                                foreach (RegistroXML r in registros)
                                {
                                    ColumnaXML colXml = r.Columnas.FirstOrDefault(p => p.Id == col.Id);

                                    if (colXml == null)
                                        colXml = r.Columnas.FirstOrDefault(p => p.Id == col.IdCfgColumna);
                                    if (colXml == null)
                                        throw new InvalidOperationException("Registro inválido");

                                    if (col.IdCfgTipoDato == new Guid("D77AD9A8-5635-4644-B762-D9C039D2304B"))
                                    {
                                        Current.NoCumple++;
                                        continue;
                                    }

                                    if (string.IsNullOrEmpty(colXml.Valor))
                                        Current.NoCumple++;
                                    else if (colXml.Valor.ToUpper() == "NO CUMPLE")
                                        Current.NoCumple++;
                                    else
                                        Current.Cumple++;
                                }
                                retValue.Add(await UpdateEvalConjuntoDC(Current, username));
                           }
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
        private async Task<EvalConjuntoDC> UpdateEvalConjuntoDC(EvalConjunto model, string username)
        {
            using (AUDEntities db = new AUDEntities())
            {
                EvalConjunto e = await db.EvalConjunto.FindAsync(model.IdConjuntoDatos, model.IdColumna);
                if (e == null)
                {
                    db.EvalConjunto.Add(model);
                }
                else
                {
                    e.Cumple = model.Cumple;
                    e.NoCumple = model.NoCumple;
                    e.UsuarioMod = username;
                    e.FechaMod = DateTime.Now;
                }
                await db.SaveChangesAsync();
            }

            return EvalMap.Map<EvalConjunto, EvalConjuntoDC>(model);
        }
        public async Task<List<EvalConjuntoDC>> GetEvalConjuntoDatos(Guid id)
        {
            try
            {
                List<EvalConjunto> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EvalConjunto.Include(p => p.Columna).Where(p => p.IdConjuntoDatos == id).ToListAsync();

                }

                List<EvalConjuntoDC> retValue = new List<EvalConjuntoDC>();
                result.ForEach(p =>
                {
                    EvalConjuntoDC r = EvalMap.Map<EvalConjuntoDC>(p);
                    r.Columna = p.Columna.Nombre;
                    retValue.Add(r);
                });

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<RegistroXML> Add(RegistroXML model, string username)
        {
            try
            {
                model = await Validate(model, true, username);
                ConjuntoDatosDC cd = await ConjuntoDatosAd.Instance.GetById(model.IdConjuntoDatos);
                if (cd.EEstado != Enums.EEstadoConjuntoDatos.Desarrollo && cd.EEstado != Enums.EEstadoConjuntoDatos.Correccion && cd.EEstado != Enums.EEstadoConjuntoDatos.Muestreo)
                {
                    throw new InvalidOperationException("El estado actual no permite realizar la operacion");
                }

                Registro toAdd = new Registro()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdConjuntoDatos = model.IdConjuntoDatos,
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
                    db.Registro.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<RegistroXML> Update(RegistroXML model, string username)
        {
            try
            {
                model = await Validate(model, true, username);
                ConjuntoDatosDC cd = await ConjuntoDatosAd.Instance.GetById(model.IdConjuntoDatos);
                if (cd.EEstado != Enums.EEstadoConjuntoDatos.Desarrollo && cd.EEstado != Enums.EEstadoConjuntoDatos.Correccion && cd.EEstado != Enums.EEstadoConjuntoDatos.Muestreo)
                {
                    throw new InvalidOperationException("El estado actual no permite realizar la operacion");
                }

                Registro toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Registro.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Orden = model.Orden;
                    toUpdate.RegistroXML = Serializer.SerializeToXml(model);
                    toUpdate.Activo = true;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return model;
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

                List<ColumnaDC> columnaDCs = await ColumnaAd.Instance.GetList(id);

                foreach (ColumnaDC c in columnaDCs)
                {
                    ColumnaXML colXml = new ColumnaXML()
                    {
                        Id = c.Id,
                        Nombre = c.Nombre,
                        Ayuda = c.Ayuda,
                        Orden = c.Orden,
                        ReadOnly = false,
                        Editable = c.Editable,
                        Tipo = c.ETipoDato,
                        Valor = "",
                        Valores = new List<string>()
                    };
                    if (c.ETipoDato == Enums.ETipoDato.Lista || c.ETipoDato == Enums.ETipoDato.MultiLista)
                    {
                        colXml.Valores = await CfgValorTipoAd.Instance.GetStringList(c.IdCfgTipoDato);
                        colXml.Valor = colXml.Valores.FirstOrDefault();
                    }

                    retValue.Columnas.Add(colXml);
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
                RegistroDC model = await RegistroAd.Instance.GetById(id);
                RegistroXML retValue = Serializer.DeserializeXml<RegistroXML>(model.RegistroXML);
                retValue.IdConjuntoDatos = model.IdConjuntoDatos;
                retValue.Activo = model.Activo;
                List<ColumnaDC> columnaDCs = await ColumnaAd.Instance.GetList(model.IdConjuntoDatos);

                foreach (ColumnaXML colXml in retValue.Columnas)
                {
                    ColumnaDC c = columnaDCs.Find(p => p.Orden == colXml.Orden);
                    if (colXml.Id != c.Id)//Actualiza el valor de la plantilla
                        colXml.Id = c.Id;
                    colXml.Nombre = c.Nombre;
                    colXml.Ayuda = c.Ayuda;
                    colXml.Tipo = c.ETipoDato;
                    colXml.Editable = c.Editable;
                    colXml.Valores = new List<string>();

                    if (c.ETipoDato == Enums.ETipoDato.Lista || c.ETipoDato == Enums.ETipoDato.MultiLista)
                    {
                        colXml.Valores = await CfgValorTipoAd.Instance.GetStringList(c.IdCfgTipoDato);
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
        public async Task<List<RegistroXML>> GetListRegistroXML(Guid id)
        {
            try
            {
                List<RegistroDC> model = await RegistroAd.Instance.GetList(id);
                List<RegistroXML> retValue = new List<RegistroXML>();

                foreach (RegistroDC r in model)
                {
                    retValue.Add(Serializer.DeserializeXml<RegistroXML>(r.RegistroXML));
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
                List<RegistroDC> model = await RegistroAd.Instance.GetList(id);
                List<ColumnaDC> Columnas = await ColumnaAd.Instance.GetList(id);
                List<RegistroXML> registrosXML = new List<RegistroXML>();
                if (municipios == null)
                    municipios = await TrMunicipioAd.Instance.GetList();

                model.ForEach(p =>
                {
                    RegistroXML m = Serializer.DeserializeXml<RegistroXML>(p.RegistroXML);
                    if (p.Activo)
                    {
                        m.Id = p.Id;
                        registrosXML.Add(m);
                    }
                });

                List<RegistroGrid> retValue = new List<RegistroGrid>();

                foreach (RegistroXML r in registrosXML)
                {
                    RegistroGrid rg = new RegistroGrid();
                    rg.Id = r.Id;
                    foreach (ColumnaXML c in r.Columnas)
                    {
                        ColumnaDC col = Columnas.FirstOrDefault(p => p.Id == c.Id);
                        if (col == null)
                        {
                            col = Columnas.FirstOrDefault(p => p.IdCfgColumna == c.Id);
                            c.Id = col.Id;
                        }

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
        public async Task<List<EvalConjuntoDC>> GetEvalConjuntoDatosByCriterio(Guid id)
        {
            try
            {
                List<EvalConjunto> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EvalConjunto.Include(p => p.Columna).Where(p => p.ConjuntoDatos.IdCriterio == id).ToListAsync();
                }

                List<EvalConjuntoDC> retValue = new List<EvalConjuntoDC>();
                result.ForEach(p =>
                {
                    EvalConjuntoDC r = EvalMap.Map<EvalConjuntoDC>(p);
                    r.Columna = p.Columna.Nombre;
                    retValue.Add(r);
                });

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
                    if (string.IsNullOrEmpty(value))
                        return null;
                    double i = 0;
                    if (double.TryParse(value, out i))
                        return i;
                    decimal d = 0M;
                    if (decimal.TryParse(value, out d))
                        return Decimal.ToInt32(d);
                    return null;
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

        public async Task<RegistroXML> Validate(RegistroXML model, bool valEmpty, string username)
        {
            try
            {
                RegistroXML empty = await GetEmpyRegistroXML(model.IdConjuntoDatos);
                List<ValidacionDC> ValidacionList = await ValidacionAd.Instance.GetList(model.IdConjuntoDatos);
                List<ColumnaDC> Columnas = await ColumnaAd.Instance.GetList(model.IdConjuntoDatos);
                AuditoriaDC aud = await AuditoriaAd.Instance.GetByConjuntoDatosId(model.IdConjuntoDatos);

                Dictionary<string, CMToken> Params = new Dictionary<string, CMToken>();
                List<string> Errors = new List<string>();

                Params.Add("FechaInicio", new CMToken(ECMTokenType.DATE, aud.FechaInicio.Value.ToString("dd/MM/yyyy"), ECMDataType.DATE, 0, "dd/MM/yyyy"));
                Params.Add("FechaFin", new CMToken(ECMTokenType.DATE, aud.FechaFin.ToString("dd/MM/yyyy"), ECMDataType.DATE, 0, "dd/MM/yyyy"));

                foreach (ColumnaXML colXML in model.Columnas)
                {

                    ColumnaDC col = Columnas.FirstOrDefault(p => p.Id == colXML.Id);
                    //if (!colXML.ReadOnly && string.IsNullOrEmpty(colXML.Valor) && col.ETipoDato != ETipoDato.Formula
                    //    && col.ETipoDato != ETipoDato.Fecha && col.ETipoDato != ETipoDato.FechaHora && valEmpty)

                    if (!colXML.ReadOnly && string.IsNullOrEmpty(colXML.Valor) && valEmpty)
                    {
                        Errors.Add("Valor Requerido: " + col.Nombre);
                        continue;
                    }

                    switch (col.ETipoDato)
                    {
                        case Enums.ETipoDato.Fecha:
                            Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.DATE, colXML.Valor, ECMDataType.DATE, 0, "dd/MM/yyyy"));
                            break;
                        case Enums.ETipoDato.FechaHora:
                            Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.DATETIME, colXML.Valor, ECMDataType.DATETIME, 0, "dd/MM/yyyy HH:mm"));
                            break;
                        case Enums.ETipoDato.Numero:
                            Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.NUMBER, colXML.Valor, ECMDataType.DECIMAL, 0, "N2"));
                            break;
                        case Enums.ETipoDato.Lista:
                        case Enums.ETipoDato.MultiLista:
                        case Enums.ETipoDato.TextBox:
                        case Enums.ETipoDato.Texto:
                            Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.STRING, colXML.Valor, ECMDataType.STRING, 0, ""));
                            break;
                        case Enums.ETipoDato.Formula:
                            try
                            {
                                CMToken result = await UtilsAd.Instance.RunParser(col.Formula, Params);
                                colXML.Valor = result.text;
                                Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.NUMBER, colXML.Valor, ECMDataType.DECIMAL, 0, ""));
                            }
                            catch (Exception e)
                            {
                                log.Error(e);
                                colXML.Valor = "";
                            }
                            break;
                    }
                }

                if (0 < Errors.Count)
                    throw new InvalidOperationException(string.Join("<br/>", Errors));

                foreach (ValidacionDC Validacion in ValidacionList)
                {
                    ColumnaXML ColDestino = model.Columnas.FirstOrDefault(p => p.Id == Validacion.IdColDestino);
                    try
                    {
                        CMToken result = await UtilsAd.Instance.RunParser(Validacion.Formula, Params);
                        if (result.type == ECMTokenType.BOOLEAN && result.text.ToUpper() == "TRUE")
                        {
                            ColDestino.ReadOnly = true;
                            ColDestino.Valor = Validacion.Valor;
                        }
                        else
                        {
                            ColDestino.ReadOnly = false;
                        }
                    }
                    catch (Exception e)
                    {
                        log.Error(e);
                        ColDestino.ReadOnly = true;
                        ColDestino.Valor = "";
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
        public async Task<List<RegistroXML>> ValidatePlantilla(Guid id, List<RegistroXML> regs, string username)
        {
            try
            {
                RegistroXML empty = await GetEmpyRegistroXML(id);

                List<ValidacionDC> ValidacionList = await ValidacionAd.Instance.GetList(id);
                List<ColumnaDC> Columnas = await ColumnaAd.Instance.GetList(id);
                AuditoriaDC aud = await AuditoriaAd.Instance.GetByConjuntoDatosId(id);

                foreach (RegistroXML model in regs)
                {
                    Dictionary<string, CMToken> Params = new Dictionary<string, CMToken>();
                    Params.Add("FechaInicio", new CMToken(ECMTokenType.DATE, aud.FechaInicio.Value.ToString("dd/MM/yyyy"), ECMDataType.DATE, 0, "dd/MM/yyyy"));
                    Params.Add("FechaFin", new CMToken(ECMTokenType.DATE, aud.FechaFin.ToString("dd/MM/yyyy"), ECMDataType.DATE, 0, "dd/MM/yyyy"));

                    foreach (ColumnaXML columnaXML in model.Columnas)
                    {
                        ColumnaDC col = Columnas.FirstOrDefault(p => p.Id == columnaXML.Id);

                        switch (col.ETipoDato)
                        {
                            case Enums.ETipoDato.Fecha:
                                Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.DATE, columnaXML.Valor, ECMDataType.DATE, 0, "dd/MM/yyyy"));
                                break;
                            case Enums.ETipoDato.FechaHora:
                                Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.DATETIME, columnaXML.Valor, ECMDataType.DATETIME, 0, "dd/MM/yyyy HH:mm"));
                                break;
                            case Enums.ETipoDato.Numero:
                                Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.NUMBER, columnaXML.Valor, ECMDataType.DECIMAL, 0, "N2"));
                                break;
                            case Enums.ETipoDato.Lista:
                            case Enums.ETipoDato.TextBox:
                            case Enums.ETipoDato.Texto:
                            case Enums.ETipoDato.MultiLista:
                                Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.STRING, columnaXML.Valor, ECMDataType.STRING, 0, ""));
                                break;
                            case Enums.ETipoDato.Formula:
                                try
                                {
                                    CMToken result = await UtilsAd.Instance.RunParser(col.Formula, Params);
                                    columnaXML.Valor = result.text;
                                    Params.Add("Col" + col.Orden, new CMToken(ECMTokenType.NUMBER, columnaXML.Valor, ECMDataType.DECIMAL, 0, ""));
                                }
                                catch (Exception e)
                                {
                                    log.Error(e);
                                    columnaXML.Valor = "";
                                }
                                break;
                        }
                    }

                    foreach (ValidacionDC Validacion in ValidacionList)
                    {
                        ColumnaXML ColDestino = model.Columnas.FirstOrDefault(p => p.Id == Validacion.IdColDestino);
                        try
                        {

                            CMToken result = await UtilsAd.Instance.RunParser(Validacion.Formula, Params);
                            if (result.type == ECMTokenType.BOOLEAN && result.text.ToUpper() == "TRUE")
                            {
                                ColDestino.ReadOnly = true;
                                ColDestino.Valor = Validacion.Valor;
                            }
                            else
                            {
                                ColumnaXML emptyCol = empty.Columnas.FirstOrDefault(p => p.Id == ColDestino.Id);
                                ColDestino.ReadOnly = false;
                            }
                        }
                        catch (Exception e)
                        {
                            log.Error(e);
                            ColDestino.Valor = "";
                        }
                    }
                }

                return regs;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}

