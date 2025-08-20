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
    public class EstandarAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(EstandarAd));
        protected static EstandarAd objControl = null;
        protected static IMapper Map = null;
        public EstandarAd()
        {
            MapperConfiguration EstandarConfig = new MapperConfiguration(cfg => cfg.CreateMap<Estandar, EstandarDC>());
            Map = EstandarConfig.CreateMapper();
        }
        public static EstandarAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new EstandarAd();
                return objControl;
            }
        }
        public async Task<List<EstandarDC>> GetList()
        {
            try
            {
                List<Estandar> result = new List<Estandar>();
                using (AUDEntities db = new AUDEntities())
                {
                }

                List<EstandarDC> retValue = new List<EstandarDC>();
                result.ForEach(p => retValue.Add(Map.Map<Estandar, EstandarDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<EstandarDC> GetById(Guid id)
        {
            try
            {
                Estandar result = null;
                using (AUDEntities db = new AUDEntities())
                {
                }
                return Map.Map<Estandar, EstandarDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<EstandarDC> Add(EstandarDC Estandar, string username)
        {
            try
            {
                Estandar toAdd = new Estandar()
                {
                    Id = Estandar.Id = Guid.NewGuid(),
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<Estandar, EstandarDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<EstandarDC> Update(EstandarDC Estandar, string username)
        {
            try
            {
                Estandar toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    //toUpdate = await db.Estandar.FindAsync(Estandar.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Activo = Estandar.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<Estandar, EstandarDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
