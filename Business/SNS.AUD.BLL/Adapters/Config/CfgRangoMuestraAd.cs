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
    public class CfgRangoMuestraAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgRangoMuestraAd));
        protected static CfgRangoMuestraAd objControl = null;
        protected static IMapper Map = null;
        public CfgRangoMuestraAd()
        {
            MapperConfiguration CfgRangoMuestraConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgRangoMuestra, CfgRangoMuestraDC>());
            Map = CfgRangoMuestraConfig.CreateMapper();
        }
        public static CfgRangoMuestraAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgRangoMuestraAd();
                return objControl;
            }
        }
        public async Task<List<CfgRangoMuestraDC>> GetList()
        {
            try
            {
                List<CfgRangoMuestra> result = new List<CfgRangoMuestra>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgRangoMuestra.OrderBy(p => p.Minimo).ToListAsync();
                }

                List<CfgRangoMuestraDC> retValue = new List<CfgRangoMuestraDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgRangoMuestra, CfgRangoMuestraDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CfgRangoMuestraDC>> GetList(Guid id)
        {
            try
            {
                List<CfgRangoMuestra> result = new List<CfgRangoMuestra>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgRangoMuestra.Where(p => p.IdCfgMuestra == id).OrderBy(p => p.Minimo).ToListAsync();
                }

                List<CfgRangoMuestraDC> retValue = new List<CfgRangoMuestraDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgRangoMuestra, CfgRangoMuestraDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgRangoMuestraDC> GetById(Guid id)
        {
            try
            {
                CfgRangoMuestra result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgRangoMuestra.FindAsync(id);
                }
                return Map.Map<CfgRangoMuestra, CfgRangoMuestraDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgRangoMuestraDC> GetById(Guid id, int totalRegistros)
        {
            try
            {
                CfgRangoMuestra result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgRangoMuestra.FirstOrDefaultAsync(p => p.IdCfgMuestra == id && p.Minimo <= totalRegistros && totalRegistros <= p.Maximo);
                }
                return Map.Map<CfgRangoMuestra, CfgRangoMuestraDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgRangoMuestraDC> Add(CfgRangoMuestraDC model, string username)
        {
            try
            {
                CfgRangoMuestra toAdd = new CfgRangoMuestra()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdCfgMuestra = model.IdCfgMuestra,
                    Minimo = model.Minimo,
                    Maximo = model.Maximo,
                    Porcentaje = model.Porcentaje,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {

                    db.CfgRangoMuestra.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgRangoMuestra, CfgRangoMuestraDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgRangoMuestraDC> Update(CfgRangoMuestraDC model, string username)
        {
            try
            {
                CfgRangoMuestra toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgRangoMuestra.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Minimo = model.Minimo;
                    toUpdate.Maximo = model.Maximo;
                    toUpdate.Porcentaje = model.Porcentaje;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgRangoMuestra, CfgRangoMuestraDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
