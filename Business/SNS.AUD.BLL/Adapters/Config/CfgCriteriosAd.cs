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
    public class CfgCriterioAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgCriterioAd));
        protected static CfgCriterioAd objControl = null;
        protected static IMapper Map = null;
        public CfgCriterioAd()
        {
            MapperConfiguration CfgCriterioConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgCriterio, CfgCriterioDC>());
            Map = CfgCriterioConfig.CreateMapper();
        }
        public static CfgCriterioAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgCriterioAd();
                return objControl;
            }
        }
        public async Task<List<CfgCriterioDC>> GetList()
        {
            try
            {
                List<CfgCriterio> result = new List<CfgCriterio>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgCriterio.Include(p => p.CfgEstandar).OrderBy(p => p.Orden).ToListAsync();
                }

                List<CfgCriterioDC> retValue = new List<CfgCriterioDC>();
                result.ForEach(p =>
                {
                    CfgCriterioDC m = Map.Map<CfgCriterio, CfgCriterioDC>(p);
                    m.Estandar = p.CfgEstandar.Nombre;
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
        public async Task<CfgCriterioDC> GetById(Guid id)
        {
            try
            {
                CfgCriterio result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgCriterio.Include(p => p.CfgEstandar).FirstOrDefaultAsync(p => p.Id == id);
                }
                CfgCriterioDC retValue = Map.Map<CfgCriterio, CfgCriterioDC>(result);
                retValue.Estandar = result.CfgEstandar.Nombre;
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgCriterioDC> Add(CfgCriterioDC cfgCriterio, string username)
        {
            try
            {
                CfgCriterio toAdd = new CfgCriterio()
                {
                    Id = cfgCriterio.Id = Guid.NewGuid(),
                    IdCfgEstandar = cfgCriterio.IdCfgEstandar,
                    Nombre = cfgCriterio.Nombre,
                    Orden = cfgCriterio.Orden,
                    Verificacion = cfgCriterio.Verificacion,
                    Situacion = cfgCriterio.Situacion,
                    Normatividad = cfgCriterio.Normatividad,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {

                    db.CfgCriterio.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgCriterio, CfgCriterioDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgCriterioDC> Update(CfgCriterioDC cfgCriterio, string username)
        {
            try
            {
                CfgCriterio toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgCriterio.FindAsync(cfgCriterio.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdCfgEstandar = cfgCriterio.IdCfgEstandar;
                    toUpdate.Nombre = cfgCriterio.Nombre;
                    toUpdate.Orden = cfgCriterio.Orden;
                    toUpdate.Verificacion = cfgCriterio.Verificacion;
                    toUpdate.Situacion = cfgCriterio.Situacion;
                    toUpdate.Normatividad = cfgCriterio.Normatividad;
                    toUpdate.Activo = cfgCriterio.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgCriterio, CfgCriterioDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
