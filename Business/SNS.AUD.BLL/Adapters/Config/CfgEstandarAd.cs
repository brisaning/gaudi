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
    public class CfgEstandarAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgEstandarAd));
        protected static CfgEstandarAd objControl = null;
        protected static IMapper Map = null;
        public CfgEstandarAd()
        {
            MapperConfiguration CfgEstandarConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgEstandar, CfgEstandarDC>());
            Map = CfgEstandarConfig.CreateMapper();
        }
        public static CfgEstandarAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgEstandarAd();
                return objControl;
            }
        }
        public async Task<List<CfgEstandarDC>> GetList()
        {
            try
            {
                List<CfgEstandar> result = new List<CfgEstandar>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgEstandar.OrderBy(p=>p.Nombre).ToListAsync();
                }

                List<CfgEstandarDC> retValue = new List<CfgEstandarDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgEstandar, CfgEstandarDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgEstandarDC> GetById(Guid id)
        {
            try
            {
                CfgEstandar result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgEstandar.FindAsync(id);
                }
                return Map.Map<CfgEstandar, CfgEstandarDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgEstandarDC> Add(CfgEstandarDC model, string username)
        {
            try
            {
                CfgEstandar toAdd = new CfgEstandar()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdCfgComponente = model.IdCfgComponente,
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

                    db.CfgEstandar.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgEstandar, CfgEstandarDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgEstandarDC> Update(CfgEstandarDC model, string username)
        {
            try
            {
                CfgEstandar toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgEstandar.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdCfgComponente = model.IdCfgComponente;
                    toUpdate.Nombre = model.Nombre;
                    toUpdate.Descripcion = model.Descripcion;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgEstandar, CfgEstandarDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
