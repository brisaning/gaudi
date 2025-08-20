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
    public class TrMunicipioAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(TrMunicipioAd));
        protected static TrMunicipioAd objControl = null;
        protected static IMapper Map = null;
        public TrMunicipioAd()
        {
            MapperConfiguration Config = new MapperConfiguration(cfg => cfg.CreateMap<TrMunicipio, TrMunicipioDC>());
            Map = Config.CreateMapper();
        }
        public static TrMunicipioAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new TrMunicipioAd();
                return objControl;
            }
        }
        public async Task<List<TrMunicipioDC>> GetList()
        {
            try
            {
                List<TrMunicipio> result = new List<TrMunicipio>();
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrMunicipio.OrderBy(p => p.Nombre).ToListAsync();
                }

                List<TrMunicipioDC> retValue = new List<TrMunicipioDC>();
                result.ForEach(p => retValue.Add(Map.Map<TrMunicipio, TrMunicipioDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<List<TrMunicipioDC>> GetList(int id)
        {
            try
            {
                List<TrMunicipio> result = new List<TrMunicipio>();
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrMunicipio.Where(p => p.IdTRDepartamento == id).OrderBy(p => p.Nombre).ToListAsync();
                }

                List<TrMunicipioDC> retValue = new List<TrMunicipioDC>();
                result.ForEach(p => retValue.Add(Map.Map<TrMunicipio, TrMunicipioDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<TrMunicipioDC> GetById(int id)
        {
            try
            {
                TrMunicipio result = null;
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.TrMunicipio.FindAsync(id);
                }
                return Map.Map<TrMunicipio, TrMunicipioDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
