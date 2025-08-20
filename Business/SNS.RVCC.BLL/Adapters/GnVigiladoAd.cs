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
    public class GnVigiladoAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(GnVigiladoAd));
        protected static GnVigiladoAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper UserMap = null;
        public GnVigiladoAd()
        {
            MapperConfiguration GnVigiladoConfig = new MapperConfiguration(cfg => cfg.CreateMap<GnVigilado, GnVigiladoDC>());
            Map = GnVigiladoConfig.CreateMapper();
            MapperConfiguration UserConfig = new MapperConfiguration(cfg => cfg.CreateMap<UserVigilado, UserVigiladoDC>());
            UserMap = UserConfig.CreateMapper();
        }
        public static GnVigiladoAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new GnVigiladoAd();
                return objControl;
            }
        }
        public async Task<List<GnVigiladoDC>> GetList()
        {
            try
            {
                List<GnVigilado> result = new List<GnVigilado>();
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.GnVigilado.ToListAsync();
                }

                List<GnVigiladoDC> retValue = new List<GnVigiladoDC>();
                result.ForEach(p => retValue.Add(Map.Map<GnVigilado, GnVigiladoDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<GnVigiladoDC>> GetList(string nit, string razonSocial)
        {
            try
            {
                if (string.IsNullOrEmpty(nit))
                    nit = "-1";
                if (string.IsNullOrEmpty(razonSocial))
                    razonSocial = "-1";

                List<GnVigilado> result = new List<GnVigilado>();
                using (RvccEntities db = new RvccEntities())
                {

                    result = await db.GnVigilado.Where(p => p.Activo == true && (p.Nit.Contains(nit) || p.RazonSocial.Contains(razonSocial))).ToListAsync();
                }

                List<GnVigiladoDC> retValue = new List<GnVigiladoDC>();
                result.ForEach(p => retValue.Add(Map.Map<GnVigilado, GnVigiladoDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<GnVigiladoDC> GetById(Guid id)
        {
            try
            {
                GnVigilado result = null;
                using (RvccEntities db = new RvccEntities())
                {
                    result = await db.GnVigilado.FindAsync(id);
                }
                return Map.Map<GnVigilado, GnVigiladoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public UserVigiladoDC GetUserVigiladoById(string id)
        {
            try
            {
                UserVigilado result = null;
                using (RvccEntities db = new RvccEntities())
                {
                    result = db.GetUserVigiladoById(id).FirstOrDefault();
                }

                return UserMap.Map<UserVigiladoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public UserVigiladoDC GetUserVigiladoByName(string userName)
        {
            try
            {
                UserVigilado result = null;
                using (RvccEntities db = new RvccEntities())
                {
                    result = db.GetUserVigiladoByName(userName).FirstOrDefault();
                }

                return UserMap.Map<UserVigiladoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
