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
    public class TrSubTipoVigiladoAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(TrSubTipoVigiladoAd));
        protected static TrSubTipoVigiladoAd objControl = null;
        protected static IMapper Map = null;
        public TrSubTipoVigiladoAd()
        {
            MapperConfiguration Config = new MapperConfiguration(cfg => cfg.CreateMap<TrSubTipoVigilado, TrSubTipoVigiladoDC>());
            Map = Config.CreateMapper();
        }
        public static TrSubTipoVigiladoAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new TrSubTipoVigiladoAd();
                return objControl;
            }
        }
        public async Task<List<TrSubTipoVigiladoDC>> GetList()
        {
            try
            {
                List<TrSubTipoVigilado> result = new List<TrSubTipoVigilado>();
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrSubTipoVigilado.ToListAsync();
                }

                List<TrSubTipoVigiladoDC> retValue = new List<TrSubTipoVigiladoDC>();
                result.ForEach(p => Map.Map<TrSubTipoVigilado, TrSubTipoVigiladoDC>(p));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<TrSubTipoVigiladoDC>> GetList(Guid idTrTipoVigilado)
        {
            try
            {
                List<TrSubTipoVigilado> result = new List<TrSubTipoVigilado>();
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrSubTipoVigilado.Where(p => p.IdTrTipoVigilado == idTrTipoVigilado).ToListAsync();
                }

                List<TrSubTipoVigiladoDC> retValue = new List<TrSubTipoVigiladoDC>();
                result.ForEach(p =>
                {
                    TrSubTipoVigiladoDC m = Map.Map<TrSubTipoVigilado, TrSubTipoVigiladoDC>(p);
                    retValue.Add(m);
                });

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<TrSubTipoVigiladoDC> GetById(Guid id)
        {
            try
            {
                TrSubTipoVigilado result = null;
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrSubTipoVigilado.FindAsync(id);
                }
                return Map.Map<TrSubTipoVigilado, TrSubTipoVigiladoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<TrSubTipoVigiladoDC> GetListByVigiladoId(Guid gnVigiladoId)
        {
            try
            {
                List<TrSubTipoVigilado> result = new List<TrSubTipoVigilado>();
                using (RvccEntities db = new RvccEntities())
                {
                    result = db.GetTrSubTipoVigilado(gnVigiladoId.ToString()).ToList();
                }

                List<TrSubTipoVigiladoDC> retValue = new List<TrSubTipoVigiladoDC>();
                result.ForEach(p =>
                {
                    TrSubTipoVigiladoDC m = Map.Map<TrSubTipoVigilado, TrSubTipoVigiladoDC>(p);
                    retValue.Add(m);
                });

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
