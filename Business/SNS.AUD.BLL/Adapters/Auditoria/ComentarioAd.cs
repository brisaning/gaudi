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
    public class ComentarioAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(ComentarioAd));
        protected static ComentarioAd objControl = null;
        protected static IMapper Map = null;
        public ComentarioAd()
        {
            MapperConfiguration ComentarioConfig = new MapperConfiguration(cfg => cfg.CreateMap<Comentario, ComentarioDC>());
            Map = ComentarioConfig.CreateMapper();
        }
        public static ComentarioAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new ComentarioAd();
                return objControl;
            }
        }
        public async Task<List<ComentarioDC>> GetList(Guid id)
        {
            try
            {
                List<Comentario> result = new List<Comentario>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Comentario.Where(p => p.IdRegistro == id).ToListAsync();
                }

                List<ComentarioDC> retValue = new List<ComentarioDC>();
                result.ForEach(p => retValue.Add(Map.Map<Comentario, ComentarioDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ComentarioDC> GetById(Guid id)
        {
            try
            {
                Comentario result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Comentario.Include(p => p.Registro).FirstOrDefaultAsync(p => p.Id == id);
                }
                ComentarioDC model = Map.Map<Comentario, ComentarioDC>(result);
                model.IdConjuntoDatos = result.Registro.IdConjuntoDatos;
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ComentarioDC> Add(ComentarioDC model, string username)
        {
            try
            {
                Comentario toAdd = new Comentario()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdRegistro = model.IdRegistro,
                    Descripcion = model.Descripcion,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.Comentario.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<Comentario, ComentarioDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ComentarioDC> Update(ComentarioDC model, string username)
        {
            try
            {
                Comentario toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Comentario.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    if (toUpdate.UsuarioReg.ToUpper() != username.ToUpper())
                        throw new InvalidOperationException("El soporte solo puede ser actualizaso por el propietario");

                    toUpdate.Descripcion = model.Descripcion;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<Comentario, ComentarioDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
