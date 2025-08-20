using AutoMapper;
using log4net;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Enums;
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
        protected static IMapper MapEGrupos = null;

        public CfgEtapaAd()
        {
            MapperConfiguration CfgEtapaConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgEtapa, CfgEtapaDC>());
            Map = CfgEtapaConfig.CreateMapper();

            MapperConfiguration CfgEtipoAuditoriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgEtapaTipoAuditoria, CfgEtapaTipoAuditoriaDC>());
            MapETipoAuditoria = CfgEtipoAuditoriaConfig.CreateMapper();

            MapperConfiguration CfgEGruposConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgEtapaGrupos, CfgEtapaGruposDC>());
            MapEGrupos = CfgEGruposConfig.CreateMapper();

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
                    Codigo = (int)etapa.Codigo,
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
                    db.InsertarSemillaEtapasTipoAuditoriaxEtapa(toAdd.Id, username);
                    // ajuste para dejar la semilla de EtapasGrupos para la nueva etapa
                    db.SP_SemillaGruposxEtapa(toAdd.Id, username);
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

                    toUpdate.Codigo = (int)model.Codigo;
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
                    result = await db.CfgEtapaTipoAuditoria.Where(e => e.IdCfgEtapa == id).OrderBy(p => p.Nombre).ToListAsync();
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

        public async Task<CfgEtapaTipoAuditoriaDC> UpdateEtapaTipoAuditoria(CfgEtapaTipoAuditoriaDC model, string username)
        {
            try
            {
                CfgEtapaTipoAuditoria etapaTipoAuditoria = null;
                using (AUDEntities db = new AUDEntities())
                {
                    etapaTipoAuditoria = await db.CfgEtapaTipoAuditoria.FindAsync(model.Id);
                    if (etapaTipoAuditoria != null)
                    {
                        //Si la asignación ya existia previamente
                        etapaTipoAuditoria.Activo = model.Activo;
                        etapaTipoAuditoria.UsuarioModificacion = username;
                        etapaTipoAuditoria.FechaModificacion = DateTime.Now;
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

        public async Task<List<CfgEtapaGruposDC>> GetEtapaGruposByIdCfgEtapa(Guid id)
        {
            try
            {
                List<CfgEtapaGrupos> result = new List<CfgEtapaGrupos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgEtapaGrupos.Where(e => e.IdCfgEtapa == id).OrderBy(p => p.IdCfgGrupos).ToListAsync();
                }

                List<CfgEtapaGruposDC> retValue = new List<CfgEtapaGruposDC>();
                result.ForEach(p => retValue.Add(MapEGrupos.Map<CfgEtapaGrupos, CfgEtapaGruposDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        
        public async Task<CfgEtapaGruposDC> UpdateEtapaGrupos(CfgEtapaGruposDC model, string username)
        {
            try
            {
                
                CfgEtapaGrupos etapaGrupos = null;
                using (AUDEntities db = new AUDEntities())
                {
                    etapaGrupos = await db.CfgEtapaGrupos.FindAsync(model.Id);
                    if (etapaGrupos != null)
                    {
                        //Si la asignación ya existia previamente
                        etapaGrupos.Activo = model.Activo;
                        //etapaGrupos.NombreGrupo = model.NombreGrupo;
                        etapaGrupos.UsuarioModificacion = username;
                        etapaGrupos.FechaModificacion = DateTime.Now;
                    }
                    await db.SaveChangesAsync(username);
                }

                return MapEGrupos.Map<CfgEtapaGrupos, CfgEtapaGruposDC>(etapaGrupos);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
