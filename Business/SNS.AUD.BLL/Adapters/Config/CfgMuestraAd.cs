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
    public class CfgMuestraAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgMuestraAd));
        protected static CfgMuestraAd objControl = null;
        protected static IMapper Map = null;
        public CfgMuestraAd()
        {
            MapperConfiguration CfgMuestraConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgMuestra, CfgMuestraDC>());
            Map = CfgMuestraConfig.CreateMapper();
        }
        public static CfgMuestraAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgMuestraAd();
                return objControl;
            }
        }
        public async Task<List<CfgMuestraDC>> GetList()
        {
            try
            {
                List<CfgMuestra> result = new List<CfgMuestra>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgMuestra.OrderBy(p => p.Nombre).ToListAsync();
                }

                List<CfgMuestraDC> retValue = new List<CfgMuestraDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgMuestra, CfgMuestraDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CfgMuestraDC>> GetList(Guid id)
        {
            try
            {
                List<CfgMuestra> result = new List<CfgMuestra>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgMuestra.Where(p => p.IdCfgConjuntoDatos == id).OrderBy(p => p.Nombre).ToListAsync();
                }

                List<CfgMuestraDC> retValue = new List<CfgMuestraDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgMuestra, CfgMuestraDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgMuestraDC> GetById(Guid id)
        {
            try
            {
                CfgMuestra result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgMuestra.FindAsync(id);
                }
                return Map.Map<CfgMuestra, CfgMuestraDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgMuestraDC> Add(CfgMuestraDC model, string username)
        {
            try
            {
                CfgMuestra toAdd = new CfgMuestra()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdCfgConjuntoDatos = model.IdCfgConjuntoDatos,
                    Nombre = model.Nombre,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {

                    db.CfgMuestra.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgMuestra, CfgMuestraDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgMuestraDC> Update(CfgMuestraDC model, string username)
        {
            try
            {
                CfgMuestra toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgMuestra.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Nombre = model.Nombre;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgMuestra, CfgMuestraDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
