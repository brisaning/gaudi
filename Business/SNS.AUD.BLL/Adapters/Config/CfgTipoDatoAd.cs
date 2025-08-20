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
    public class CfgTipoDatoAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgTipoDatoAd));
        protected static CfgTipoDatoAd objControl = null;
        protected static IMapper Map = null;
        public CfgTipoDatoAd()
        {
            MapperConfiguration CfgTipoDatoConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgTipoDato, CfgTipoDatoDC>());
            Map = CfgTipoDatoConfig.CreateMapper();
        }
        public static CfgTipoDatoAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgTipoDatoAd();
                return objControl;
            }
        }
        public async Task<List<CfgTipoDatoDC>> GetList()
        {
            try
            {
                List<CfgTipoDato> result = new List<CfgTipoDato>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgTipoDato.OrderBy(p=>p.Nombre).ToListAsync();
                }

                List<CfgTipoDatoDC> retValue = new List<CfgTipoDatoDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgTipoDato, CfgTipoDatoDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgTipoDatoDC> GetById(Guid id)
        {
            try
            {
                CfgTipoDato result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgTipoDato.FindAsync(id);
                }
                return Map.Map<CfgTipoDato, CfgTipoDatoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgTipoDatoDC> Add(CfgTipoDatoDC cfgTipoDato, string username)
        {
            try
            {
                CfgTipoDato toAdd = new CfgTipoDato()
                {
                    Id = cfgTipoDato.Id = Guid.NewGuid(),
                    Nombre = cfgTipoDato.Nombre,
                    Enum = (int)cfgTipoDato.Enum,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgTipoDato.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgTipoDato, CfgTipoDatoDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgTipoDatoDC> Update(CfgTipoDatoDC cfgTipoDato, string username)
        {
            try
            {
                CfgTipoDato toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgTipoDato.FindAsync(cfgTipoDato.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();
                    toUpdate.Nombre = cfgTipoDato.Nombre;
                    toUpdate.Enum = (int)cfgTipoDato.Enum;
                    toUpdate.Activo = cfgTipoDato.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgTipoDato, CfgTipoDatoDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
