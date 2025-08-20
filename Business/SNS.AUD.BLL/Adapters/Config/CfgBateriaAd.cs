using AutoMapper;
using log4net;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.Adapters
{
    public class CfgBateriaAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgBateriaAd));
        protected static CfgBateriaAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper CriterioMap = null;
        protected static IMapper CfgCriterioMap = null;
        public CfgBateriaAd()
        {
            MapperConfiguration CfgBateriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgBateria, CfgBateriaDC>());
            Map = CfgBateriaConfig.CreateMapper();
            MapperConfiguration CriterioBateriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<CriterioBateria, CfgCriterioBateriaDC>());
            CriterioMap = CriterioBateriaConfig.CreateMapper();
            MapperConfiguration CfgCriterioBateriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgCriterioBateria, CfgCriterioBateriaDC>());
            CfgCriterioMap = CfgCriterioBateriaConfig.CreateMapper();
        }
        public static CfgBateriaAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgBateriaAd();
                return objControl;
            }
        }
        public async Task<List<CfgBateriaDC>> GetList()
        {
            try
            {
                List<CfgBateria> result = new List<CfgBateria>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgBateria.Include(p => p.TrSubTipoVigilado).OrderBy(p => p.FechaInicio).ToListAsync();
                }

                List<CfgBateriaDC> retValue = new List<CfgBateriaDC>();
                result.ForEach(p =>
                {
                    CfgBateriaDC m = Map.Map<CfgBateria, CfgBateriaDC>(p);
                    m.TrSubTipo = p.TrSubTipoVigilado.Descripcion;

                    retValue.Add(m);
                });
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgBateriaDC> GetById(Guid id)
        {
            try
            {
                CfgBateria result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgBateria.Include(p => p.TrSubTipoVigilado).FirstOrDefaultAsync(p => p.Id == id);
                }

                CfgBateriaDC model = Map.Map<CfgBateria, CfgBateriaDC>(result);
                model.IdTrTipo = result.TrSubTipoVigilado.IdTrTipoVigilado;
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgBateriaDC> Add(CfgBateriaDC model, string username)
        {
            try
            {
                CfgBateria toAdd = new CfgBateria()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdTrSubTipo = model.IdTrSubTipo,
                    Descripcion = model.Descripcion,
                    FechaInicio = model.FechaInicio,
                    FechaFin = model.FechaFin,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {

                    db.CfgBateria.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgBateria, CfgBateriaDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgBateriaDC> Update(CfgBateriaDC model, string username)
        {
            try
            {
                CfgBateria toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgBateria.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdTrSubTipo = model.IdTrSubTipo;
                    toUpdate.Descripcion = model.Descripcion;
                    toUpdate.FechaInicio = model.FechaInicio;
                    toUpdate.FechaFin = model.FechaFin;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgBateria, CfgBateriaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<CfgCriterioBateriaDC> GetCriterios(Guid id)
        {
            try
            {
                List<CriterioBateria> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetCfgCriterioBateria(id.ToString()).OrderBy(p=>p.Orden).ToList();
                }

                List<CfgCriterioBateriaDC> model = new List<CfgCriterioBateriaDC>();
                result.ForEach(p => model.Add(CriterioMap.Map<CriterioBateria, CfgCriterioBateriaDC>(p)));
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgCriterioBateriaDC> EditCriterio(CfgCriterioBateriaDC model, string username)
        {
            try
            {
                CfgCriterioBateria criterio = null;
                using (AUDEntities db = new AUDEntities())
                {
                    criterio = await db.CfgCriterioBateria.FindAsync(model.IdCfgBateria, model.IdCfgCriterio);
                    if (criterio != null)
                    {
                        //Si la asignación ya existia previamente
                        criterio.Activo = model.Activo;
                        criterio.UsuarioMod = username;
                        criterio.FechaMod = DateTime.Now;
                    }
                    else
                    {
                        criterio = new CfgCriterioBateria
                        {
                            IdCfgBateria = model.IdCfgBateria,
                            IdCfgCriterio = model.IdCfgCriterio,
                            Activo = model.Activo,
                            UsuarioReg = username,
                            FechaReg = DateTime.Now,
                            UsuarioMod = username,
                            FechaMod = DateTime.Now
                        };
                        db.CfgCriterioBateria.Add(criterio);
                    }
                    await db.SaveChangesAsync(username);
                }

                return CfgCriterioMap.Map<CfgCriterioBateria, CfgCriterioBateriaDC>(criterio);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
