using AutoMapper;
using log4net;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Enums;
using SNS.AUD.DAL.Model;
using SNS.Utils;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.Adapters
{
    public class AuditoriaAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(AuditoriaAd));
        protected static AuditoriaAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper ItemMap = null;
        protected static IMapper VerMap = null;
        protected static IMapper ArchivosMap = null;
        protected static IMapper TipoArchivoMap = null;
        protected static IMapper HistoricoMap = null;

        public AuditoriaAd()
        {
            MapperConfiguration AuditoriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<Auditoria, AuditoriaDC>());
            Map = AuditoriaConfig.CreateMapper();
            MapperConfiguration ItemAuditoriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<AuditoriaItem, AuditoriaItemDC>());
            ItemMap = ItemAuditoriaConfig.CreateMapper();
            MapperConfiguration VerAuditoriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<AuditoriasVer, AuditoriasVerDC>());
            VerMap = VerAuditoriaConfig.CreateMapper();
            MapperConfiguration AuditoriaArchivosConfig = new MapperConfiguration(cfg => cfg.CreateMap<AuditoriaArchivos, AuditoriaArchivosDC>());
            ArchivosMap = AuditoriaArchivosConfig.CreateMapper();
            MapperConfiguration TipoArchivoConfig = new MapperConfiguration(cfg => cfg.CreateMap<TipoArchivo, TipoArchivoDC>());
            TipoArchivoMap = TipoArchivoConfig.CreateMapper();
            MapperConfiguration HistoricoConfig = new MapperConfiguration(cfg => cfg.CreateMap<GetHistoricoXAuditoria_Result, HistoricoXAuditoriaDC>());
            HistoricoMap = HistoricoConfig.CreateMapper();
        }
        public static AuditoriaAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new AuditoriaAd();
                return objControl;
            }
        }
        public async Task<List<AuditoriaDC>> GetList()
        {
            try
            {
                List<Auditoria> result = new List<Auditoria>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Auditoria.ToListAsync();
                }

                List<AuditoriaDC> retValue = new List<AuditoriaDC>();
                result.ForEach(p => retValue.Add(Map.Map<Auditoria, AuditoriaDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<AuditoriaDC> GetById(Guid id)
        {
            try
            {
                Auditoria result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Auditoria.Include(p => p.GnVigilado/*Auditado*/).FirstOrDefaultAsync(p => p.Id == id);
                }

                AuditoriaDC model = Map.Map<Auditoria, AuditoriaDC>(result);
                model.Auditado = result.GnVigilado/*Auditado*/.Nit + "-" + result.GnVigilado/*Auditado*/.RazonSocial;
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<AuditoriaDC> GetByConjuntoDatosId(Guid id)
        {
            try
            {
                Auditoria result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    ConjuntoDatos cd = await db.ConjuntoDatos.FindAsync(id);
                    Criterio c = await db.Criterio.FindAsync(cd.IdCriterio);
                    Estandar e = await db.Estandar.FindAsync(c.IdEstandar);
                    result = await db.Auditoria.FindAsync(e.IdAuditoria);
                }

                return Map.Map<Auditoria, AuditoriaDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// permite obtener la trazavilidad de los estados de la Auditoria 
        /// </summary>
        /// <param name="id">IdAuditoria</param>
        /// <returns>list de historico de estados y cambios realizados</returns>
        public List<HistoricoXAuditoriaDC> GetListHistoricoXAuditoria(Guid id)
        {
            try
            {
                List<GetHistoricoXAuditoria_Result> result = null;

                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetHistoricoXAuditoria(id).OrderBy(p => p.FechaRegistro).ToList();
                }

                List<HistoricoXAuditoriaDC> model = new List<HistoricoXAuditoriaDC>();
                result.ForEach(p => model.Add(HistoricoMap.Map<GetHistoricoXAuditoria_Result, HistoricoXAuditoriaDC>(p)));
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        
        public async Task<AuditoriaDC> Add(AuditoriaDC model, string username)
        {
            try
            {
                model.Id = Guid.NewGuid();
                Auditoria result = null;

                DateTime Fechahoy = DateTime.Now;

                List<CfgPeriodoDC> Periodos = await CfgPeriodoAd.Instance.GetList();

                if (Periodos.Count() > 0)
                {
                    CfgPeriodoDC Periodo = Periodos.Where(x => x.Activo == true).FirstOrDefault();

                    if (Periodo != null)
                    { 
                        model.Periodo = (int)Periodo.Periodicidad;
                        model.FechaInicio = Periodo.FechaInicialCorte;
                        model.FechaFin = Periodo.FechaFinalCorte;
                        /// se deja temporalmente por tema prioritario productivo.
                        //model.FechaInicio = DateTime.ParseExact("01/01/2022", "dd/MM/yyyy", null);
                        //model.FechaFin = DateTime.ParseExact("30/06/2022", "dd/MM/yyyy", null);

                        //if (model.FechaInicio > Fechahoy)
                        //    throw new InvalidOperationException("La fecha inicio de la auditoría no puede ser mayor a la fecha actual.");

                        //var RangoInicio = new DateTime(DateTime.Now.Year - 1, 1, 1).ToString("dd/MM/yyyy");
                        //if (model.FechaInicio < new DateTime(DateTime.Now.Year - 1, 1, 1))
                        //    throw new InvalidOperationException($"La fecha inicio de la auditoría no puede ser menor a {RangoInicio}.");

                        //model.FechaInicio = new DateTime(model.FechaInicio.Value.Year, model.FechaInicio.Value.Month, 1);

                        //switch (model.EPeriodo)
                        //{
                        //    //case Enums.EPeriodicidad.Mensual:
                        //    //    model.FechaFin = model.FechaInicio.Value.AddMonths(1).AddDays(-1);
                        //    //    break;
                        //    //case Enums.EPeriodicidad.Trimestral:
                        //    //    model.FechaFin = model.FechaInicio.Value.AddMonths(3).AddDays(-1);
                        //    //    break;
                        //    case Enums.EPeriodicidad.Semestral:
                        //        model.FechaFin = model.FechaInicio.Value.AddMonths(6).AddDays(-1);
                        //        break;
                        //    case Enums.EPeriodicidad.Anual:
                        //        model.FechaFin = model.FechaInicio.Value.AddMonths(12).AddDays(-1);
                        //        break;
                        //}

                        using (AUDEntities db = new AUDEntities())
                        {
                            result = db.CreateAuditoria(Serializer.SerializeToXml(model), username).FirstOrDefault();
                        }
                }

                }
                else
                {
                    throw new InvalidOperationException("No existen periodos. Comuniquese con el Administrador.");
                }
                
                return Map.Map<Auditoria, AuditoriaDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<AuditoriaItemDC> GetListByIdAuditor(Guid id, string username)
        {
            try
            {
                List<AuditoriaItem> result = null;

                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetAuditorias(id.ToString()).OrderBy(p => p.Nit).ToList();
                }

                List<AuditoriaItemDC> model = new List<AuditoriaItemDC>();
                result.ForEach(p => model.Add(ItemMap.Map<AuditoriaItem, AuditoriaItemDC>(p)));
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<AuditoriasVerDC> GetListByVerificador(Guid id, string username)
        {
            try
            {
                List<AuditoriasVer> result = null;

                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetAuditoriasByVerificador(id.ToString()).ToList();
                }

                List<AuditoriasVerDC> model = new List<AuditoriasVerDC>();
                result.ForEach(p => model.Add(VerMap.Map<AuditoriasVer, AuditoriasVerDC>(p)));
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<AuditoriaDC> Update(AuditoriaDC Auditoria, string username)
        {
            try
            {
                Auditoria toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Auditoria.FindAsync(Auditoria.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Activo = Auditoria.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<Auditoria, AuditoriaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<AuditoriaDC> UpdateState(AuditoriaDC model, string username)
        {
            try
            {
                AuditoriaDC aud = await GetById(model.Id);
                //Inicio - Ajuste para cuando la auditoria esta cancelada JLR
                if (aud.EEstado == EEstadoAuditoria.Cancelada || aud.EEstado == EEstadoAuditoria.Finalizada || aud.EEstado == EEstadoAuditoria.CerradaIncumpleD
                    || aud.EEstado == EEstadoAuditoria.CerradaIncumpleV || aud.EEstado == EEstadoAuditoria.CerradaIncumpleC || aud.EEstado == EEstadoAuditoria.CerradaIncumpleCC)
                    throw new InvalidOperationException("Actualización no permitida, Auditoria en estado bloqueante");
                //Fin - Ajuste JLR
                if (aud.EEstado == Enums.EEstadoAuditoria.Desarrollo && model.EEstado != Enums.EEstadoAuditoria.Verificacion)
                    throw new InvalidOperationException("Actualización no permitida");

                if (aud.EEstado == Enums.EEstadoAuditoria.Finalizada)
                    throw new InvalidOperationException("Actualización no permitida");

                if (aud.EEstado == Enums.EEstadoAuditoria.Verificacion && model.EEstado != Enums.EEstadoAuditoria.Finalizada)
                    throw new InvalidOperationException("Actualización no permitida");

                List<CriterioDC> criterios = await CriterioAd.Instance.GetList(model.Id);
                if (model.EEstado == Enums.EEstadoAuditoria.Verificacion && 0 < criterios.Count(p => p.EEstado != Enums.EEstadoCriterio.Verificacion && p.EEstado != Enums.EEstadoCriterio.Finalizado))
                    throw new InvalidOperationException("Por favor guarde todos los criterios de la auditoria");

                if (0 < criterios.Count(p => p.EEstado == Enums.EEstadoCriterio.Correccion))
                    model.EEstado = Enums.EEstadoAuditoria.Correccion;

                if (model.EEstado == Enums.EEstadoAuditoria.Finalizada && 0 < criterios.Count(p => p.EEstado != Enums.EEstadoCriterio.Finalizado))
                    throw new InvalidOperationException("Por favor verifique todos los criterios de la auditoria");
                
                // Ajuste cuando la auditoria este en un estado y se quiera pasar al mismo.
                //if (model.EEstado == Enums.EEstadoAuditoria.Correccion || model.EEstado != Enums.EEstadoAuditoria.Verificacion)
                //    throw new InvalidOperationException("No se proceso modificacion, favor validar el estado de la auditoría.");

                Auditoria toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Auditoria.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();
                    toUpdate.Estado = model.Estado;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<Auditoria, AuditoriaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<List<TipoArchivoDC>> GetTipoArchivos()
        {
            try
            {
                List<TipoArchivo> result = null;
                List<TipoArchivoDC> model = new List<TipoArchivoDC>();

                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.TipoArchivo.ToListAsync();
                }

                foreach (var reg in result)
                {
                    var toAdd = TipoArchivoMap.Map<TipoArchivo, TipoArchivoDC>(reg);
                    model.Add(toAdd);
                }

                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<List<AuditoriaArchivosDC>> AuditoriaFirmadoGetById(Guid id)
        {
            try
            {
                List<AuditoriaArchivos> result = null;
                List<AuditoriaArchivosDC> model = new List<AuditoriaArchivosDC>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.AuditoriaArchivos.Include(y => y.TipoArchivo).Where(x => x.IdAuditoria == id && x.TipoArchivo.Codigo == ETipoArchivo.RptAuditoria.ToString()).ToListAsync();
                }

                foreach (var reg in result)
                {
                    var toAdd = ArchivosMap.Map<AuditoriaArchivos, AuditoriaArchivosDC>(reg);
                    toAdd.sTipoArchivo = reg.TipoArchivo.Codigo.ToString();

                    model.Add(toAdd);
                }

                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<AuditoriaArchivosDC> AuditoriaFirmadoAdd(AuditoriaArchivosDC model, string username)
        {
            try
            {
                var hoy = DateTime.Now;
                var folder = System.Configuration.ConfigurationManager.AppSettings["Repositorio"];
                var path = @"Auditoria\RptAuditoria\";

                //Actualizo los campos faltantes
                var Contenido = Convert.FromBase64String(model.ContenidoArchivo);

                model.Id = Guid.NewGuid();
                model.Extension = Path.GetExtension(model.Nombre);
                model.NombreHomologado = $"ReporteAuditoria.{model.IdAuditoria}.{hoy.Year}.{hoy.Month}.{hoy.Day}.{hoy.Hour}.{hoy.Minute}.{hoy.Second}{model.Extension}";

                using (AUDEntities db = new AUDEntities())
                {
                    model.IdTipoArchivo = (await db.TipoArchivo.FirstOrDefaultAsync(x => x.Codigo == ETipoArchivo.RptAuditoria.ToString())).Id;
                }

                model.Activo = true;
                model.Tamano = Contenido.Length;

                var filePath = Path.Combine(folder + path + model.NombreHomologado);
                model.RutaDestino = filePath;

                model.FechaReg = hoy;
                model.UsuarioReg = username;
                model.FechaMod = hoy;
                model.UsuarioMod = username;

                //Si no existe el directorio, lo intenta crear
                if (!Directory.Exists(folder + path))
                    Directory.CreateDirectory(folder + path);

                AuditoriaArchivos AA;
                using (AUDEntities db = new AUDEntities())
                {
                    AA = await db.AuditoriaArchivos.FirstOrDefaultAsync(x => x.IdAuditoria == model.IdAuditoria && x.TipoArchivo.Codigo == ETipoArchivo.RptAuditoria.ToString());

                    //Si no existe, crea un nuevo registro
                    if (AA == null)
                    {
                        //Guarda el Archivo en el repositorio
                        File.WriteAllBytes(filePath, Contenido);

                        //Crea registro en BD
                        AA = new AuditoriaArchivos()
                        {
                            Id = model.Id,
                            IdAuditoria = model.IdAuditoria,
                            Nombre = model.Nombre,
                            NombreHomologado = model.NombreHomologado,
                            IdTipoArchivo = model.IdTipoArchivo,
                            Extension = model.Extension,
                            Activo = model.Activo,
                            Tamano = model.Tamano,
                            RutaDestino = model.RutaDestino,
                            FechaReg = model.FechaReg,
                            UsuarioReg = model.UsuarioReg
                        };
                        db.AuditoriaArchivos.Add(AA);
                    }
                    else
                    {
                        //Buscar archivo en repositorio y lo elimina
                        if (File.Exists(AA.RutaDestino))
                            File.Delete(AA.RutaDestino);

                        //Guarda el Archivo en el repositorio
                        File.WriteAllBytes(filePath, Contenido);

                        AA.Nombre = model.Nombre;
                        AA.NombreHomologado = model.NombreHomologado;
                        AA.IdTipoArchivo = model.IdTipoArchivo;
                        AA.Extension = model.Extension;
                        AA.Activo = model.Activo;
                        AA.Tamano = model.Tamano;
                        AA.RutaDestino = model.RutaDestino;
                        AA.UsuarioMod = model.UsuarioMod;
                        AA.FechaMod = model.FechaMod;
                    }
                    await db.SaveChangesAsync(username);
                }

                return ArchivosMap.Map<AuditoriaArchivos, AuditoriaArchivosDC>(AA);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<AuditoriaArchivosDC> AuditoriaDownload(Guid id)
        {
            try
            {
                AuditoriaArchivos result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.AuditoriaArchivos.FirstOrDefaultAsync(x => x.Id == id);
                }

                var model = ArchivosMap.Map<AuditoriaArchivos, AuditoriaArchivosDC>(result);

                var Byte = File.ReadAllBytes(model.RutaDestino);

                model.ContenidoArchivo = Convert.ToBase64String(Byte);

                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<List<AuditoriaArchivosDC>> AuditoriaArchivosGetById(Guid id)
        {
            try
            {
                List<AuditoriaArchivos> result = null;
                List<AuditoriaArchivosDC> model = new List<AuditoriaArchivosDC>();
                using (AUDEntities db = new AUDEntities())
                {
                    //result = await db.AuditoriaArchivos.Include(y => y.TipoArchivo).Where(x => x.IdAuditoria == id
                    //                                                                            && (x.TipoArchivo.Codigo == ETipoArchivo.Acto.ToString()
                    //                                                                            || x.TipoArchivo.Codigo == ETipoArchivo.Resolucion.ToString())).ToListAsync();
                    result = await db.AuditoriaArchivos.Include(y => y.TipoArchivo).Where(x => x.IdAuditoria == id
                                                                                                && (x.TipoArchivo.Codigo == ETipoArchivo.Acto.ToString()
                                                                                                || x.TipoArchivo.Codigo == ETipoArchivo.Acta.ToString())).ToListAsync();
                }

                foreach (var reg in result)
                {
                    var toAdd = ArchivosMap.Map<AuditoriaArchivos, AuditoriaArchivosDC>(reg);
                    //toAdd.sTipoArchivo = (reg.TipoArchivo.Codigo.ToString() == ETipoArchivo.Resolucion.ToString()) ? "Resolución" : reg.TipoArchivo.Codigo.ToString();
                    toAdd.sTipoArchivo = (reg.TipoArchivo.Codigo.ToString() == ETipoArchivo.Acto.ToString()) ? "Acto" : reg.TipoArchivo.Codigo.ToString();

                    model.Add(toAdd);
                }

                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<AuditoriaArchivosDC> AuditoriaArchivosAdd(AuditoriaArchivosDC model, string username)
        {
            try
            {
                var hoy = DateTime.Now;
                var folder = System.Configuration.ConfigurationManager.AppSettings["Repositorio"];
                var path = @"Auditoria\Archivos\";

                //Actualizo los campos faltantes
                var Contenido = Convert.FromBase64String(model.ContenidoArchivo);

                model.Id = Guid.NewGuid();
                model.Extension = Path.GetExtension(model.Nombre);

                using (AUDEntities db = new AUDEntities())
                {
                    var TipoArchivo = await db.TipoArchivo.FirstOrDefaultAsync(x => x.Id == model.IdTipoArchivo);
                    model.IdTipoArchivo = TipoArchivo.Id;
                    model.NombreHomologado = $"{TipoArchivo.Codigo}.{model.IdAuditoria}.{hoy.Year}.{hoy.Month}.{hoy.Day}.{hoy.Hour}.{hoy.Minute}.{hoy.Second}{model.Extension}";
                }

                model.Activo = true;
                model.Tamano = Contenido.Length;

                var filePath = Path.Combine(folder + path + model.NombreHomologado);
                model.RutaDestino = filePath;

                model.FechaReg = hoy;
                model.UsuarioReg = username;
                model.FechaMod = hoy;
                model.UsuarioMod = username;

                //Si no existe el directorio, lo intenta crear
                if (!Directory.Exists(folder + path))
                    Directory.CreateDirectory(folder + path);

                AuditoriaArchivos AA;
                using (AUDEntities db = new AUDEntities())
                {
                    AA = await db.AuditoriaArchivos.FirstOrDefaultAsync(x => x.IdAuditoria == model.IdAuditoria && x.IdTipoArchivo == model.IdTipoArchivo);

                    //Si no existe, crea un nuevo registro
                    if (AA == null)
                    {
                        //Guarda el Archivo en el repositorio
                        File.WriteAllBytes(filePath, Contenido);

                        //Crea registro en BD
                        AA = new AuditoriaArchivos()
                        {
                            Id = model.Id,
                            IdAuditoria = model.IdAuditoria,
                            Nombre = model.Nombre,
                            NombreHomologado = model.NombreHomologado,
                            IdTipoArchivo = model.IdTipoArchivo,
                            Extension = model.Extension,
                            Activo = model.Activo,
                            Tamano = model.Tamano,
                            RutaDestino = model.RutaDestino,
                            FechaReg = model.FechaReg,
                            UsuarioReg = model.UsuarioReg
                        };
                        db.AuditoriaArchivos.Add(AA);
                    }
                    else
                    {
                        //Buscar archivo en repositorio y lo elimina
                        if (File.Exists(AA.RutaDestino))
                            File.Delete(AA.RutaDestino);

                        //Guarda el Archivo en el repositorio
                        File.WriteAllBytes(filePath, Contenido);

                        AA.Nombre = model.Nombre;
                        AA.NombreHomologado = model.NombreHomologado;
                        AA.IdTipoArchivo = model.IdTipoArchivo;
                        AA.Extension = model.Extension;
                        AA.Activo = model.Activo;
                        AA.Tamano = model.Tamano;
                        AA.RutaDestino = model.RutaDestino;
                        AA.UsuarioMod = model.UsuarioMod;
                        AA.FechaMod = model.FechaMod;
                    }
                    await db.SaveChangesAsync(username);
                }

                return ArchivosMap.Map<AuditoriaArchivos, AuditoriaArchivosDC>(AA);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
       
    }
}
