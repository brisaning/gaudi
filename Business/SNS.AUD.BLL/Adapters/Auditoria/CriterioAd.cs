using AutoMapper;
using log4net;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Enums;
using SNS.AUD.DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.Adapters
{
    public class CriterioAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CriterioAd));
        protected static CriterioAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper HMap = null;
        public CriterioAd()
        {
            MapperConfiguration CriterioConfig = new MapperConfiguration(cfg => cfg.CreateMap<Criterio, CriterioDC>());
            Map = CriterioConfig.CreateMapper();
            MapperConfiguration HCriterioConfig = new MapperConfiguration(cfg => cfg.CreateMap<Hallazgo, HallazgoDC>());
            HMap = HCriterioConfig.CreateMapper();
        }
        public static CriterioAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CriterioAd();
                return objControl;
            }
        }
        public async Task<List<CriterioDC>> GetList()
        {
            try
            {
                List<Criterio> result = new List<Criterio>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Criterio.ToListAsync();
                }

                List<CriterioDC> retValue = new List<CriterioDC>();
                result.ForEach(p => retValue.Add(Map.Map<Criterio, CriterioDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CriterioDC>> GetList(Guid id)
        {
            try
            {
                List<Criterio> result = new List<Criterio>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Criterio.Include(p => p.Estandar).Where(p => p.Estandar.IdAuditoria == id).OrderBy(p => p.Orden).ToListAsync();
                }

                List<CriterioDC> retValue = new List<CriterioDC>();
                result.ForEach(p =>
                {
                    CriterioDC m = Map.Map<Criterio, CriterioDC>(p);
                    m.NombreEstandar = p.Estandar.Nombre;
                    retValue.Add(m);
                }
                );
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CriterioDC> GetById(Guid id)
        {
            try
            {
                Criterio result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Criterio.Include(p => p.Estandar).FirstOrDefaultAsync(p => p.Id == id);
                }
                CriterioDC retValue = Map.Map<Criterio, CriterioDC>(result);
                retValue.IdAuditoria = result.Estandar.IdAuditoria;
                retValue.NombreEstandar = result.Estandar.Nombre;
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CriterioDC> UpdateState(CriterioDC model, string username)
        {
            try
            {
                bool tienehallazgo = false;
                bool hactivo = false;
                bool ccumple = false;

                CriterioDC criterio = await GetById(model.Id);
                if (model.Hallazgos == null)
                    model.Hallazgos = new List<HallazgoDC>();
                //Flujos Permitidos
                if (criterio.EEstado == model.EEstado)
                    throw new InvalidOperationException("Actualización no permitida");

                if (criterio.EEstado == EEstadoCriterio.Verificacion && model.EEstado != EEstadoCriterio.Finalizado)
                    throw new InvalidOperationException("Actualización no permitida ");

                if (criterio.EEstado == EEstadoCriterio.Desarrollo && model.EEstado != EEstadoCriterio.Verificacion)
                    throw new InvalidOperationException("Actualización no permitida");

                if (criterio.EEstado == EEstadoCriterio.Finalizado)
                    throw new InvalidOperationException("Actualización no permitida ");

                List<ConjuntoDatosDC> cd = await ConjuntoDatosAd.Instance.GetList(model.Id);
               
                // Se comentarean las dos lineas para validar por estado de criterio
                //if (model.EEstado == EEstadoCriterio.Verificacion && 0 < cd.Count(p => p.EEstado != EEstadoConjuntoDatos.Verificacion))
                //    throw new InvalidOperationException("Por favor diligencie y guarde toda la información solicitada");
                // 1. Cuando el Criterio esta en Desarrollo
                if (model.EEstado == EEstadoCriterio.Desarrollo && 0 < cd.Count(p => p.EEstado != EEstadoConjuntoDatos.Verificacion))
                    throw new InvalidOperationException("Por favor diligencie y guarde toda la información solicitada");
                // 2. Cuando el criterio esta en Verificacion
                if (model.EEstado == EEstadoCriterio.Verificacion && (cd.Count(p => p.EEstado == EEstadoConjuntoDatos.Desarrollo) + cd.Count(p => p.EEstado == EEstadoConjuntoDatos.Muestreo)) > 0)
                    throw new InvalidOperationException("Por favor diligencie y guarde toda la información solicitada");
                // 3. Cuando el criterio esta en Correccion
                if (model.EEstado == EEstadoCriterio.Correccion && (cd.Count(p => p.EEstado == EEstadoConjuntoDatos.Desarrollo) + cd.Count(p => p.EEstado == EEstadoConjuntoDatos.Muestreo)) > 0)
                    throw new InvalidOperationException("Por favor diligencie y guarde toda la información solicitada");
                if (0 < cd.Count(p => p.EEstado == EEstadoConjuntoDatos.Correccion))
                    model.EEstado = EEstadoCriterio.Correccion;

                if (model.EEstado == EEstadoCriterio.Finalizado && 0 < cd.Count(p => p.EEstado != EEstadoConjuntoDatos.Finalizado))
                    throw new InvalidOperationException("Por favor diligencie y guarde toda la información solicitada");

                //if (model.EEstado == EEstadoCriterio.Verificacion)
                //{
                    List<EvalConjuntoDC> eval = await ConjuntoDatosAd.Instance.GetEvalConjuntoDatosByCriterio(model.Id);
                    if (0 < eval.Sum(p => p.NoCumple) && model.Hallazgos != null && 0 == model.Hallazgos.Count(p => p.Activo == true))
                    {
                      if(model.EEstado == EEstadoCriterio.Desarrollo || model.EEstado == EEstadoCriterio.Verificacion)
                            throw new InvalidOperationException("Debe Seleccionar al menos un Hallazgo");
                    }
                    if (eval.Sum(p => p.NoCumple) == 0)
                    { hactivo = false; }     // CUMPLE 
                    else 
                    { hactivo = true; }    // NO CUMPLE 
                //}

                using (AUDEntities db = new AUDEntities())
                {
                    Criterio toUpdate = await db.Criterio.Include(p => p.Hallazgo).FirstOrDefaultAsync(p => p.Id == model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Estado = model.Estado;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;

                    foreach (Hallazgo h in toUpdate.Hallazgo)
                    {
                        HallazgoDC hDC = model.Hallazgos.FirstOrDefault(p => p.Id == h.Id);
                            h.Activo = hactivo;
                    }

                    tienehallazgo = !(toUpdate.Hallazgo.Where(h => h.Activo == true).FirstOrDefault() is null);

                    if (tienehallazgo == true)
                    { ccumple = false; }
                    else
                    { ccumple = true; }

                    if (model.EEstado == EEstadoCriterio.Verificacion || model.EEstado == EEstadoCriterio.Correccion)
                    {
                        toUpdate.Cumple = ccumple;
                    }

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
        public async Task<List<HallazgoDC>> GetHallazgos(Guid id, string username)
        {
            try
            {
                List<Hallazgo> result = null;

                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Hallazgo.Where(p => p.IdCriterio == id).ToListAsync();
                }

                List<HallazgoDC> retValue = new List<HallazgoDC>();
                result.ForEach(p => retValue.Add(Map.Map<Hallazgo, HallazgoDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
