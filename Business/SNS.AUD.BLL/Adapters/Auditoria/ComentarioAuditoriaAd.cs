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
    public class ComentarioAuditoriaAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(ComentarioAuditoriaAd));
        protected static ComentarioAuditoriaAd objControl = null;
        protected static IMapper Map = null;
        public ComentarioAuditoriaAd()
        {
            MapperConfiguration ComentarioConfig = new MapperConfiguration(cfg => cfg.CreateMap<ComentarioAuditoria, ComentarioAuditoriaDC>());
            Map = ComentarioConfig.CreateMapper();
        }
        public static ComentarioAuditoriaAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new ComentarioAuditoriaAd();
                return objControl;
            }
        }
        public async Task<List<ComentarioAuditoriaDC>> GetList(Guid id)
        {
            try
            {
                List<ComentarioAuditoria> result = new List<ComentarioAuditoria>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.ComentarioAuditoria.Where(p => p.IdAuditoria == id).ToListAsync();
                }

                List<ComentarioAuditoriaDC> retValue = new List<ComentarioAuditoriaDC>();
                result.ForEach(p => retValue.Add(Map.Map<ComentarioAuditoria, ComentarioAuditoriaDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ComentarioAuditoriaDC> GetById(Guid id)
        {
            try
            {
                ComentarioAuditoria result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.ComentarioAuditoria.Include(p => p.IdAuditoria).FirstOrDefaultAsync(p => p.Id == id);
                }
                ComentarioAuditoriaDC model = Map.Map<ComentarioAuditoria, ComentarioAuditoriaDC>(result);
                //model.IdConjuntoDatos = result.Registro.IdConjuntoDatos;
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ComentarioAuditoriaDC> Add(ComentarioAuditoriaDC model, string username)
        {
            try
            {
                ComentarioAuditoria toAdd = new ComentarioAuditoria()
                {
                    Id = model.Id = Guid.NewGuid(),
                    Descripcion = model.Descripcion,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.ComentarioAuditoria.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<ComentarioAuditoria, ComentarioAuditoriaDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ComentarioAuditoriaDC> Update(ComentarioAuditoriaDC model, string username)
        {
            try
            {
                ComentarioAuditoria toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.ComentarioAuditoria.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    if (toUpdate.UsuarioReg.ToUpper() != username.ToUpper())
                        throw new InvalidOperationException("El soporte solo puede ser actualizaso por el propietario");

                    toUpdate.Descripcion = model.Descripcion;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<ComentarioAuditoria, ComentarioAuditoriaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
