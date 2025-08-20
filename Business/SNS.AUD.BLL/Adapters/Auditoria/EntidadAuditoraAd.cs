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
    public class EntidadAuditoraAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(EntidadAuditoraAd));
        protected static EntidadAuditoraAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper EntidadMap = null;
        public EntidadAuditoraAd()
        {
            MapperConfiguration EntidadAuditoraConfig = new MapperConfiguration(cfg => cfg.CreateMap<EntidadAuditora, EntidadAuditoraDC>());
            Map = EntidadAuditoraConfig.CreateMapper();
            MapperConfiguration EntidadAudConfig = new MapperConfiguration(cfg => cfg.CreateMap<EntidadAud, EntidadAudDC>());
            EntidadMap = EntidadAuditoraConfig.CreateMapper();
        }
        public static EntidadAuditoraAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new EntidadAuditoraAd();
                return objControl;
            }
        }
        public async Task<List<EntidadAuditoraDC>> GetList()
        {
            try
            {
                List<EntidadAuditora> result = new List<EntidadAuditora>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EntidadAuditora.Include(p => p.TrSubTipoVigilado).ToListAsync();
                }

                List<EntidadAuditoraDC> retValue = new List<EntidadAuditoraDC>();
                result.ForEach(p =>
                {
                    EntidadAuditoraDC m = Map.Map<EntidadAuditora, EntidadAuditoraDC>(p);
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
        public async Task<EntidadAuditoraDC> GetById(Guid id)
        {
            try
            {
                EntidadAuditora result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EntidadAuditora.Include(p => p.TrSubTipoVigilado).FirstOrDefaultAsync(p => p.Id == id);
                }

                EntidadAuditoraDC model = Map.Map<EntidadAuditora, EntidadAuditoraDC>(result);
                model.IdTrTipo = result.TrSubTipoVigilado.IdTrTipoVigilado;
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<EntidadAuditoraDC> Add(EntidadAuditoraDC model, string username)
        {
            try
            {
                EntidadAuditora toAdd = new EntidadAuditora()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdTrSubTipo = model.IdTrSubTipo,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.EntidadAuditora.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<EntidadAuditora, EntidadAuditoraDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<EntidadAuditoraDC> Update(EntidadAuditoraDC EntidadAuditora, string username)
        {
            try
            {
                EntidadAuditora toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.EntidadAuditora.FindAsync(EntidadAuditora.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdTrSubTipo = EntidadAuditora.IdTrSubTipo;
                    toUpdate.Activo = EntidadAuditora.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<EntidadAuditora, EntidadAuditoraDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<EntidadAudDC> GetEntidadesAuditadasList(Guid idTrSubTipo, string username)
        {
            try
            {
                List<EntidadAud> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetEntidadesAuditadasBySubTipo(idTrSubTipo.ToString()).ToList();
                }
                List<EntidadAudDC> model = new List<EntidadAudDC>();
                result.ForEach(p => model.Add(EntidadMap.Map<EntidadAud, EntidadAudDC>(p)));
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
