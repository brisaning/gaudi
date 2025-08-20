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
    public class ValidacionAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(ValidacionAd));
        protected static ValidacionAd objControl = null;
        protected static IMapper Map = null;
        public ValidacionAd()
        {
            MapperConfiguration ValidacionConfig = new MapperConfiguration(cfg => cfg.CreateMap<Validacion, ValidacionDC>());
            Map = ValidacionConfig.CreateMapper();
        }
        public static ValidacionAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new ValidacionAd();
                return objControl;
            }
        }
        public async Task<List<ValidacionDC>> GetList()
        {
            try
            {
                List<Validacion> result = new List<Validacion>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Validacion.ToListAsync();
                }

                List<ValidacionDC> retValue = new List<ValidacionDC>();
                result.ForEach(p => retValue.Add(Map.Map<Validacion, ValidacionDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<ValidacionDC>> GetList(Guid id)
        {
            try
            {
                List<Validacion> result = new List<Validacion>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Validacion.Where(p => p.IdConjuntoDatos == id).ToListAsync();
                }

                List<ValidacionDC> retValue = new List<ValidacionDC>();
                result.ForEach(p => retValue.Add(Map.Map<Validacion, ValidacionDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ValidacionDC> GetById(Guid id)
        {
            try
            {
                Validacion result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Validacion.FindAsync(id);
                }
                return Map.Map<Validacion, ValidacionDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
