using AutoMapper;
using log4net;
using SNS.RVCC.BLL.DataContracts;
using SNS.RVCC.DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace SNS.RVCC.BLL.Adapters
{
    public class TrDepartamentoAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(TrDepartamentoAd));
        protected static TrDepartamentoAd objControl = null;
        protected static IMapper Map = null;
        public TrDepartamentoAd()
        {
            MapperConfiguration Config = new MapperConfiguration(cfg => cfg.CreateMap<TrDepartamento, TrDepartamentoDC>());
            Map = Config.CreateMapper();
        }
        public static TrDepartamentoAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new TrDepartamentoAd();
                return objControl;
            }
        }
        public async Task<List<TrDepartamentoDC>> GetList()
        {
            try
            {
                List<TrDepartamento> result = new List<TrDepartamento>();
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrDepartamento.OrderBy(p => p.Nombre).ToListAsync();
                }

                List<TrDepartamentoDC> retValue = new List<TrDepartamentoDC>();
                result.ForEach(p => retValue.Add(Map.Map<TrDepartamento, TrDepartamentoDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<TrDepartamentoDC> GetById(int id)
        {
            try
            {
                TrDepartamento result = null;
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrDepartamento.FindAsync(id);
                }
                return Map.Map<TrDepartamento, TrDepartamentoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
