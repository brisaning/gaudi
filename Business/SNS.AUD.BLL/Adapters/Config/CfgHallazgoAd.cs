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
    public class CfgHallazgoAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgHallazgoAd));
        protected static CfgHallazgoAd objControl = null;
        protected static IMapper Map = null;
        public CfgHallazgoAd()
        {
            MapperConfiguration CfgHallazgoConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgHallazgo, CfgHallazgoDC>());
            Map = CfgHallazgoConfig.CreateMapper();
        }
        public static CfgHallazgoAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgHallazgoAd();
                return objControl;
            }
        }
        public async Task<List<CfgHallazgoDC>> GetList()
        {
            try
            {
                List<CfgHallazgo> result = new List<CfgHallazgo>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgHallazgo.OrderBy(p => p.Nombre).ToListAsync();
                }

                List<CfgHallazgoDC> retValue = new List<CfgHallazgoDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgHallazgo, CfgHallazgoDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CfgHallazgoDC>> GetList(Guid id)
        {
            try
            {
                List<CfgHallazgo> result = new List<CfgHallazgo>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgHallazgo.Where(p => p.IdCfgCriterio == id).ToListAsync();
                }

                List<CfgHallazgoDC> retValue = new List<CfgHallazgoDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgHallazgo, CfgHallazgoDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgHallazgoDC> GetById(Guid id)
        {
            try
            {
                CfgHallazgo result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgHallazgo.FindAsync(id);
                }
                return Map.Map<CfgHallazgo, CfgHallazgoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgHallazgoDC> Add(CfgHallazgoDC model, string username)
        {
            try
            {
                CfgHallazgo toAdd = new CfgHallazgo()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdCfgCriterio = model.IdCfgCriterio,
                    Nombre = model.Nombre,
                    Descripcion = model.Descripcion,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {

                    db.CfgHallazgo.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgHallazgo, CfgHallazgoDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgHallazgoDC> Update(CfgHallazgoDC CfgHallazgo, string username)
        {
            try
            {
                CfgHallazgo toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgHallazgo.FindAsync(CfgHallazgo.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Nombre = CfgHallazgo.Nombre;
                    toUpdate.Descripcion = CfgHallazgo.Descripcion;
                    toUpdate.Activo = CfgHallazgo.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgHallazgo, CfgHallazgoDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
