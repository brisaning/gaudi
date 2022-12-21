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
    public class CfgEtapaAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgEtapaAd));
        protected static CfgEtapaAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper MapETipoAuditoria = null;
        
        public CfgEtapaAd()
        {
            MapperConfiguration CfgEtapaConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgEtapa, CfgEtapaDC>());
            Map = CfgEtapaConfig.CreateMapper();

            MapperConfiguration CfgEtipoAuditoriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgEtapaTipoAuditoria, CfgEtapaTipoAuditoriaDC>());
            MapETipoAuditoria = CfgEtipoAuditoriaConfig.CreateMapper();
        }

        public static CfgEtapaAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgEtapaAd();
                return objControl;
            }
        }

        public async Task<List<CfgEtapaDC>> GetList()
        {
            try
            {
                List<CfgEtapa> result = new List<CfgEtapa>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgEtapa.OrderBy(p => p.Codigo).ToListAsync();
                }

                List<CfgEtapaDC> retValue = new List<CfgEtapaDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgEtapa, CfgEtapaDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgEtapaDC> GetById(Guid id)
        {
            try
            {
                CfgEtapa result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgEtapa.FindAsync(id);
                }
                return Map.Map<CfgEtapa, CfgEtapaDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgEtapaDC> Add(CfgEtapaDC etapa, string username)
        {
            try
            {
                CfgEtapa toAdd = new CfgEtapa()
                {
                    Id = etapa.Id = Guid.NewGuid(),
                    Codigo = etapa.Codigo,
                    Nombre = etapa.Nombre,
                    DiasNotificaAnt=etapa.DiasNotificaAnt,
                    FechaInicial = etapa.FechaInicial,
                    FechaFinal = etapa.FechaFinal,
                    Activo = true,
                    IdCfgPeriodo = etapa.IdCfgPeriodo,
                    UsuarioCreacion = username,
                    FechaCreacion = DateTime.Now,
                    UsuarioModificacion = username,
                    FechaModificacion = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgEtapa.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgEtapa, CfgEtapaDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgEtapaDC> Update(CfgEtapaDC model, string username)
        {
            try
            {
                CfgEtapa toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgEtapa.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Codigo = model.Codigo;
                    toUpdate.Nombre = model.Nombre;
                    toUpdate.DiasNotificaAnt = model.DiasNotificaAnt;
                    toUpdate.FechaInicial = model.FechaInicial;
                    toUpdate.FechaFinal = model.FechaFinal;
                    toUpdate.Activo = model.Activo;
                    toUpdate.IdCfgPeriodo = model.IdCfgPeriodo;
                    toUpdate.UsuarioModificacion = username;
                    toUpdate.FechaModificacion = DateTime.Now;

                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgEtapa, CfgEtapaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<List<CfgEtapaTipoAuditoriaDC>> GetEtapaTipoAuditoriaByIdCfgEtapa(Guid id)
        {
            try
            {
                List<CfgEtapaTipoAuditoria> result = new List<CfgEtapaTipoAuditoria>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgEtapaTipoAuditoria.Where(e=>e.IdCfgEtapa== id).OrderBy(p => p.IdCfgEtapa).ToListAsync();
                }

                List<CfgEtapaTipoAuditoriaDC> retValue = new List<CfgEtapaTipoAuditoriaDC>();
                result.ForEach(p => retValue.Add(MapETipoAuditoria.Map<CfgEtapaTipoAuditoria, CfgEtapaTipoAuditoriaDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }       

        public async Task<CfgEtapaTipoAuditoriaDC> EditEtapaTipoAuditoria(CfgEtapaTipoAuditoria model, string username)
        {
            try
            {
                CfgEtapaTipoAuditoria etapaTipoAuditoria = null;
                using (AUDEntities db = new AUDEntities())
                {
                    etapaTipoAuditoria = await db.CfgEtapaTipoAuditoria.FindAsync(model.IdCfgEtapa,model.IdTrSubTipoVigilado);
                    if (etapaTipoAuditoria != null)
                    {
                        //Si la asignación ya existia previamente
                       // etapaTipoAuditoria.Activo = model.Activo;
                        etapaTipoAuditoria.UsuarioModificacion = username;
                        etapaTipoAuditoria.FechaModificacion = DateTime.Now;
                    }
                    else
                    {
                        etapaTipoAuditoria = new CfgEtapaTipoAuditoria
                        {
                            Id = model.Id = Guid.NewGuid(),
                            IdCfgEtapa = model.IdCfgEtapa,
                            IdTrSubTipoVigilado = model.IdTrSubTipoVigilado,
                            //Activo = model.Activo,
                            UsuarioCreacion = username,
                            FechaCreacion = DateTime.Now,
                            UsuarioModificacion = username,
                            FechaModificacion = DateTime.Now
                        };
                        db.CfgEtapaTipoAuditoria.Add(etapaTipoAuditoria);
                    }
                    await db.SaveChangesAsync(username);
                }

                return MapETipoAuditoria.Map<CfgEtapaTipoAuditoria, CfgEtapaTipoAuditoriaDC>(etapaTipoAuditoria);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

    }
}
