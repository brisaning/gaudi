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
    public class TrTipoVigiladoAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(TrTipoVigiladoAd));
        protected static TrTipoVigiladoAd objControl = null;
        protected static IMapper Map = null;
        public TrTipoVigiladoAd()
        {
            MapperConfiguration Config = new MapperConfiguration(cfg => cfg.CreateMap<TrTipoVigilado, TrTipoVigiladoDC>());
            Map = Config.CreateMapper();
        }
        public static TrTipoVigiladoAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new TrTipoVigiladoAd();
                return objControl;
            }
        }
        public async Task<List<TrTipoVigiladoDC>> GetList()
        {
            try
            {
                List<TrTipoVigilado> result = new List<TrTipoVigilado>();
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrTipoVigilado.OrderBy(p => p.Descripcion).ToListAsync();
                }

                List<TrTipoVigiladoDC> retValue = new List<TrTipoVigiladoDC>();
                result.ForEach(p => retValue.Add(Map.Map<TrTipoVigilado, TrTipoVigiladoDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<TrTipoVigiladoDC> GetById(Guid id)
        {
            try
            {
                TrTipoVigilado result = null;
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrTipoVigilado.FindAsync(id);
                }
                return Map.Map<TrTipoVigilado, TrTipoVigiladoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
