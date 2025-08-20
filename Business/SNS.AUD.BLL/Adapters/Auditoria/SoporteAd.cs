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
    public class SoporteAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(SoporteAd));
        protected static SoporteAd objControl = null;
        protected static IMapper Map = null;
        public SoporteAd()
        {
            MapperConfiguration SoporteConfig = new MapperConfiguration(cfg => cfg.CreateMap<Soporte, SoporteDC>());
            Map = SoporteConfig.CreateMapper();
        }
        public static SoporteAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new SoporteAd();
                return objControl;
            }
        }
        public async Task<List<SoporteDC>> GetList(Guid id)
        {
            try
            {
                List<SoporteDC> model = null;
                using (AUDEntities db = new AUDEntities())
                {
                    model = await db.Soporte.Include(p => p.Registro).Where(p => p.IdRegistro == id).Select(p => new SoporteDC
                    {
                        Id = p.Id,
                        IdRegistro = p.IdRegistro,
                        IdConjuntoDatos = p.Registro.IdConjuntoDatos,
                        NombreArchivo = p.NombreArchivo,
                        Archivo = null,
                        Activo = p.Activo,
                        FechaReg = p.FechaReg,
                        UsuarioReg = p.UsuarioReg,
                        FechaMod = p.FechaMod,
                        UsuarioMod = p.UsuarioMod
                    }).ToListAsync();
                }

                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<SoporteDC> GetById(Guid id)
        {
            try
            {
                Soporte result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Soporte.FindAsync(id);
                }
                return Map.Map<Soporte, SoporteDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<SoporteDC> Add(SoporteDC model, string username)
        {
            try
            {
                ConjuntoDatosDC cd = await ConjuntoDatosAd.Instance.GetById(model.IdConjuntoDatos);
                //if (cd.EEstado == Enums.EEstadoConjuntoDatos.Verificacion)
                if (cd.EEstado != Enums.EEstadoConjuntoDatos.Desarrollo && cd.EEstado != Enums.EEstadoConjuntoDatos.Correccion && cd.EEstado != Enums.EEstadoConjuntoDatos.Muestreo)
                {
                    throw new InvalidOperationException("El estado actual no permite realizar la operacion");
                }

                Soporte toAdd = new Soporte()
                {
                    Id = model.Id = Guid.NewGuid(),
                    IdRegistro = model.IdRegistro,
                    NombreArchivo = model.NombreArchivo,
                    Archivo = Convert.FromBase64String(model.Base64),
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.Soporte.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }
                model.Archivo = null;
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<SoporteDC> Update(SoporteDC model, string username)
        {
            try
            {
                ConjuntoDatosDC cd = await ConjuntoDatosAd.Instance.GetById(model.IdConjuntoDatos);
                if (cd.EEstado != Enums.EEstadoConjuntoDatos.Desarrollo && cd.EEstado != Enums.EEstadoConjuntoDatos.Correccion)
                {
                    throw new InvalidOperationException("El estado actual no permite realizar la operacion");
                }

                Soporte toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Soporte.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    if (toUpdate.UsuarioReg.ToUpper() != username.ToUpper())
                        throw new InvalidOperationException("El soporte solo puede ser actualizaso por el propietario");

                    toUpdate.NombreArchivo = model.NombreArchivo;
                    toUpdate.Archivo = Convert.FromBase64String(model.Base64);
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<Soporte, SoporteDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
