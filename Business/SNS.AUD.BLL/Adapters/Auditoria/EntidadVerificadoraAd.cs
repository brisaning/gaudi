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
    public class EntidadVerificadoraAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(EntidadVerificadoraAd));
        protected static EntidadVerificadoraAd objControl = null;
        protected static IMapper Map = null;
        public EntidadVerificadoraAd()
        {
            MapperConfiguration EntidadVerificadoraConfig = new MapperConfiguration(cfg => cfg.CreateMap<EntidadVerificadora, EntidadVerificadoraDC>());
            Map = EntidadVerificadoraConfig.CreateMapper();
        }
        public static EntidadVerificadoraAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new EntidadVerificadoraAd();
                return objControl;
            }
        }
        public async Task<List<EntidadVerificadoraDC>> GetList()
        {
            try
            {
                List<EntidadVerificadora> result = new List<EntidadVerificadora>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EntidadVerificadora.Include(p => p.TrSubTipoVigilado).ToListAsync();
                }

                List<EntidadVerificadoraDC> retValue = new List<EntidadVerificadoraDC>();
                result.ForEach(p =>
                {
                    EntidadVerificadoraDC m = Map.Map<EntidadVerificadora, EntidadVerificadoraDC>(p);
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
        public async Task<List<EntidadVerificadoraDC>> GetList(Guid idEntidadAuditora)
        {
            try
            {
                List<EntidadVerificadora> result = new List<EntidadVerificadora>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EntidadVerificadora.Include(p => p.TrSubTipoVigilado).Where(p => p.IdEntidadAuditora == idEntidadAuditora).ToListAsync();
                }

                List<EntidadVerificadoraDC> retValue = new List<EntidadVerificadoraDC>();
                result.ForEach(p =>
                {
                    EntidadVerificadoraDC m = Map.Map<EntidadVerificadora, EntidadVerificadoraDC>(p);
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
        public async Task<EntidadVerificadoraDC> GetById(Guid id)
        {
            try
            {
                EntidadVerificadora result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.EntidadVerificadora.Include(p => p.TrSubTipoVigilado).FirstOrDefaultAsync(p => p.Id == id);
                }

                EntidadVerificadoraDC model = Map.Map<EntidadVerificadora, EntidadVerificadoraDC>(result);
                model.IdTrTipo = result.TrSubTipoVigilado.IdTrTipoVigilado;
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<EntidadVerificadoraDC> Add(EntidadVerificadoraDC model, string username)
        {
            try
            {
                EntidadVerificadora toAdd = new EntidadVerificadora()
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
                    db.EntidadVerificadora.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<EntidadVerificadora, EntidadVerificadoraDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<EntidadVerificadoraDC> Update(EntidadVerificadoraDC EntidadVerificadora, string username)
        {
            try
            {
                EntidadVerificadora toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.EntidadVerificadora.FindAsync(EntidadVerificadora.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdTrSubTipo = EntidadVerificadora.IdTrSubTipo;
                    toUpdate.Activo = EntidadVerificadora.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<EntidadVerificadora, EntidadVerificadoraDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
