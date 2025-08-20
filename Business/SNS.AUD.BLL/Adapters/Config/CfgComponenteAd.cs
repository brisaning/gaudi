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
    public class CfgComponenteAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgComponenteAd));
        protected static CfgComponenteAd objControl = null;
        protected static IMapper Map = null;
        public CfgComponenteAd()
        {
            MapperConfiguration CfgComponenteConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgComponente, CfgComponenteDC>());
            Map = CfgComponenteConfig.CreateMapper();
        }
        public static CfgComponenteAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgComponenteAd();
                return objControl;
            }
        }
        public async Task<List<CfgComponenteDC>> GetList()
        {
            try
            {
                List<CfgComponente> result = new List<CfgComponente>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgComponente.OrderBy(p=>p.Nombre).ToListAsync();
                }

                List<CfgComponenteDC> retValue = new List<CfgComponenteDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgComponente, CfgComponenteDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgComponenteDC> GetById(Guid id)
        {
            try
            {
                CfgComponente result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgComponente.FindAsync(id);
                }
                return Map.Map<CfgComponente, CfgComponenteDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgComponenteDC> Add(CfgComponenteDC CfgComponente, string username)
        {
            try
            {
                CfgComponente toAdd = new CfgComponente()
                {
                    Id = CfgComponente.Id = Guid.NewGuid(),
                    Nombre = CfgComponente.Nombre,
                    Descripcion = CfgComponente.Descripcion,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgComponente.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgComponente, CfgComponenteDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgComponenteDC> Update(CfgComponenteDC CfgComponente, string username)
        {
            try
            {
                CfgComponente toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgComponente.FindAsync(CfgComponente.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Nombre = CfgComponente.Nombre;
                    toUpdate.Descripcion = CfgComponente.Descripcion;
                    toUpdate.Activo = CfgComponente.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgComponente, CfgComponenteDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
