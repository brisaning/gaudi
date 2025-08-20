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
    public class EntidadAuditadaAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(EntidadAuditadaAd));
        protected static EntidadAuditadaAd objControl = null;
        protected static IMapper Map = null;
        public EntidadAuditadaAd()
        {
            MapperConfiguration EntidadAuditadaConfig = new MapperConfiguration(cfg => cfg.CreateMap<EntidadAuditada, EntidadAuditadaDC>());
            Map = EntidadAuditadaConfig.CreateMapper();
        }
        public static EntidadAuditadaAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new EntidadAuditadaAd();
                return objControl;
            }
        }
        public async Task<List<EntidadAuditadaDC>> GetList()
        {
            try
            {
                List<EntidadAuditada> result = new List<EntidadAuditada>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EntidadAuditada.Include(p => p.TrSubTipoVigilado).ToListAsync();
                }

                List<EntidadAuditadaDC> retValue = new List<EntidadAuditadaDC>();
                result.ForEach(p =>
                {
                    EntidadAuditadaDC m = Map.Map<EntidadAuditada, EntidadAuditadaDC>(p);
                    m.TrSubTipo = p.TrSubTipoVigilado.Descripcion;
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
        public async Task<List<EntidadAuditadaDC>> GetList(Guid idEntidadAuditora)
        {
            try
            {
                List<EntidadAuditada> result = new List<EntidadAuditada>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EntidadAuditada.Include(p => p.TrSubTipoVigilado).Where(p => p.IdEntidadAuditora == idEntidadAuditora).ToListAsync();
                }

                List<EntidadAuditadaDC> retValue = new List<EntidadAuditadaDC>();
                result.ForEach(p =>
                {
                    EntidadAuditadaDC m = Map.Map<EntidadAuditada, EntidadAuditadaDC>(p);
                    m.TrSubTipo = p.TrSubTipoVigilado.Descripcion;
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
        public async Task<EntidadAuditadaDC> GetById(Guid id)
        {
            try
            {
                EntidadAuditada result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EntidadAuditada.Include(p => p.TrSubTipoVigilado).FirstOrDefaultAsync(p => p.Id == id);
                }

                EntidadAuditadaDC model = Map.Map<EntidadAuditada, EntidadAuditadaDC>(result);
                model.IdTrTipo = result.TrSubTipoVigilado.IdTrTipoVigilado;
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<EntidadAuditadaDC> Add(EntidadAuditadaDC model, string username)
        {
            try
            {
                EntidadAuditada toAdd = new EntidadAuditada()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdEntidadAuditora = model.IdEntidadAuditora,
                    IdTrSubTipo = model.IdTrSubTipo,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.EntidadAuditada.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<EntidadAuditada, EntidadAuditadaDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<EntidadAuditadaDC> Update(EntidadAuditadaDC EntidadAuditada, string username)
        {
            try
            {
                EntidadAuditada toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.EntidadAuditada.FindAsync(EntidadAuditada.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdTrSubTipo = EntidadAuditada.IdTrSubTipo;
                    toUpdate.Activo = EntidadAuditada.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<EntidadAuditada, EntidadAuditadaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
