using AutoMapper;
using log4net;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.Adapters
{
    public class CfgEtapaTipoAuditoriaAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgEtapaAd));
        protected static CfgEtapaTipoAuditoriaAd objControl = null;
        protected static IMapper Map = null;
        public CfgEtapaTipoAuditoriaAd()
        {
            MapperConfiguration CfgPeriodoConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgEtapaTipoAuditoria, CfgEtapaTipoAuditoriaDC>());
            Map = CfgPeriodoConfig.CreateMapper();
        }

        public static CfgEtapaTipoAuditoriaAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgEtapaTipoAuditoriaAd();
                return objControl;
            }
        }

        public async Task<List<CfgEtapaTipoAuditoriaDC>> GetList()
        {
            try
            {
                List<CfgEtapaTipoAuditoria> result = new List<CfgEtapaTipoAuditoria>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgEtapaTipoAuditoria.OrderBy(p => p.Id).ToListAsync();
                }

                List<CfgEtapaTipoAuditoriaDC> retValue = new List<CfgEtapaTipoAuditoriaDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgEtapaTipoAuditoria, CfgEtapaTipoAuditoriaDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgEtapaTipoAuditoriaDC> GetById(Guid id)
        {
            try
            {
                CfgEtapaTipoAuditoria result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgEtapaTipoAuditoria.FindAsync(id);
                }
                return Map.Map<CfgEtapaTipoAuditoria, CfgEtapaTipoAuditoriaDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgEtapaTipoAuditoriaDC> Add(CfgEtapaTipoAuditoriaDC etapaAud, string username)
        {
            try
            {
                CfgEtapaTipoAuditoria toAdd = new CfgEtapaTipoAuditoria()
                {
                    Id = etapaAud.Id = Guid.NewGuid(),
                    IdCfgEtapa= etapaAud.IdCfgEtapa,
                    IdTrSubTipoVigilado= etapaAud.IdTrSubTipoVigilado,                    
                    UsuarioCreacion = username,
                    FechaCreacion = DateTime.Now,
                    UsuarioModificacion = username,
                    FechaModificacion = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgEtapaTipoAuditoria.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgEtapaTipoAuditoria, CfgEtapaTipoAuditoriaDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgEtapaTipoAuditoriaDC> Update(CfgEtapaTipoAuditoriaDC model, string username)
        {
            try
            {
                CfgEtapaTipoAuditoria toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgEtapaTipoAuditoria.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdCfgEtapa = model.IdCfgEtapa;
                    toUpdate.IdTrSubTipoVigilado = model.IdTrSubTipoVigilado;                   
                    toUpdate.UsuarioModificacion = username;
                    toUpdate.FechaModificacion = DateTime.Now;

                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgEtapaTipoAuditoria, CfgEtapaTipoAuditoriaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
