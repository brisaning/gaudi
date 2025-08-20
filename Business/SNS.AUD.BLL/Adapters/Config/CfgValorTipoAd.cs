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
    public class CfgValorTipoAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgValorTipoAd));
        protected static CfgValorTipoAd objControl = null;
        protected static IMapper Map = null;
        public CfgValorTipoAd()
        {
            MapperConfiguration CfgValorTipoConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgValorTipo, CfgValorTipoDC>());
            Map = CfgValorTipoConfig.CreateMapper();
        }
        public static CfgValorTipoAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgValorTipoAd();
                return objControl;
            }
        }
        public async Task<List<CfgValorTipoDC>> GetList()
        {
            try
            {
                List<CfgValorTipo> result = new List<CfgValorTipo>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgValorTipo.ToListAsync();
                }

                List<CfgValorTipoDC> retValue = new List<CfgValorTipoDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgValorTipo, CfgValorTipoDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CfgValorTipoDC>> GetList(Guid id)
        {
            try
            {
                List<CfgValorTipo> result = new List<CfgValorTipo>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgValorTipo.Where(p => p.IdCfgTipoDato == id).OrderBy(p => p.Valor).ToListAsync();
                }

                List<CfgValorTipoDC> retValue = new List<CfgValorTipoDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgValorTipo, CfgValorTipoDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<List<string>> GetStringList(Guid id)
        {
            try
            {
                List<string> result = new List<string>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgValorTipo.Where(p => p.IdCfgTipoDato == id && p.Activo == true).OrderBy(p => p.Valor).Select(p => p.Valor).ToListAsync();
                }
                return result;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgValorTipoDC> GetById(Guid id)
        {
            try
            {
                CfgValorTipo result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgValorTipo.FindAsync(id);
                }
                return Map.Map<CfgValorTipo, CfgValorTipoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgValorTipoDC> Add(CfgValorTipoDC CfgValorTipo, string username)
        {
            try
            {
                CfgValorTipo toAdd = new CfgValorTipo()
                {
                    Id = CfgValorTipo.Id = Guid.NewGuid(),
                    IdCfgTipoDato = CfgValorTipo.IdCfgTipoDato,
                    Valor = CfgValorTipo.Valor,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgValorTipo.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgValorTipo, CfgValorTipoDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgValorTipoDC> Update(CfgValorTipoDC CfgValorTipo, string username)
        {
            try
            {
                CfgValorTipo toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgValorTipo.FindAsync(CfgValorTipo.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Valor = CfgValorTipo.Valor;
                    toUpdate.Activo = CfgValorTipo.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgValorTipo, CfgValorTipoDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
