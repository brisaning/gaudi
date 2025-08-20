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
    public class RegistroAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(RegistroAd));
        protected static RegistroAd objControl = null;
        protected static IMapper Map = null;
        public RegistroAd()
        {
            MapperConfiguration RegistroConfig = new MapperConfiguration(cfg => cfg.CreateMap<Registro, RegistroDC>());
            Map = RegistroConfig.CreateMapper();
        }
        public static RegistroAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new RegistroAd();
                return objControl;
            }
        }
        public async Task<List<RegistroDC>> GetList()
        {
            try
            {
                List<Registro> result = new List<Registro>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Registro.ToListAsync();
                }

                List<RegistroDC> retValue = new List<RegistroDC>();
                result.ForEach(p => retValue.Add(Map.Map<Registro, RegistroDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<RegistroDC>> GetList(Guid id)
        {
            try
            {
                List<Registro> result = new List<Registro>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Registro.Where(p => p.IdConjuntoDatos == id).OrderBy(p => p.Orden).ToListAsync();
                }

                List<RegistroDC> retValue = new List<RegistroDC>();
                result.ForEach(p => retValue.Add(Map.Map<Registro, RegistroDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<int> Count(Guid id)
        {
            try
            {
                using (AUDEntities db = new AUDEntities())
                {
                    return await db.Registro.CountAsync(p => p.IdConjuntoDatos == id);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<RegistroDC> GetById(Guid id)
        {
            try
            {
                Registro result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Registro.FindAsync(id);
                }
                return Map.Map<Registro, RegistroDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
