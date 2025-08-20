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
    public class ModuloAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(ModuloAd));
        protected static ModuloAd objControl = null;
        protected static IMapper ModuloMap = null;
        protected static IMapper ModuloRolMap = null;
        protected static IMapper RolesModuloMap = null;
        public ModuloAd()
        {
            MapperConfiguration ModuloConfig = new MapperConfiguration(cfg => cfg.CreateMap<Modulo, ModuloDC>());
            ModuloMap = ModuloConfig.CreateMapper();
            MapperConfiguration ModuloRolConfig = new MapperConfiguration(cfg => cfg.CreateMap<ModuloRol, ModuloRolDC>());
            ModuloRolMap = ModuloRolConfig.CreateMapper();
            MapperConfiguration RolesModuloConfig = new MapperConfiguration(cfg => cfg.CreateMap<RolesModulo, RolesModuloDC>());
            RolesModuloMap = RolesModuloConfig.CreateMapper();
        }
        public static ModuloAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new ModuloAd();
                return objControl;
            }
        }
        public async Task<List<ModuloDC>> GetList()
        {
            try
            {
                List<Modulo> result = new List<Modulo>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Modulo.ToListAsync();
                }

                List<ModuloDC> retValue = new List<ModuloDC>();
                result.ForEach(p => retValue.Add(ModuloMap.Map<Modulo, ModuloDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ModuloDC> GetById(Guid id)
        {
            try
            {
                Modulo result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Modulo.FindAsync(id);
                }
                return ModuloMap.Map<Modulo, ModuloDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ModuloDC> Add(ModuloDC modulo, string username)
        {
            try
            {
                Modulo toAdd = new Modulo()
                {
                    Id = modulo.Id = Guid.NewGuid(),
                    Nombre = modulo.Nombre,
                    Icono = modulo.Icono,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {

                    db.Modulo.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return ModuloMap.Map<Modulo, ModuloDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ModuloDC> Update(ModuloDC modulo, string username)
        {
            try
            {
                Modulo toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Modulo.FindAsync(modulo.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Nombre = modulo.Nombre;
                    toUpdate.Icono = modulo.Icono;
                    toUpdate.Activo = modulo.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return ModuloMap.Map<Modulo, ModuloDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<RolesModuloDC> GetRoles(Guid moduloId)
        {
            try
            {
                List<RolesModulo> result = new List<RolesModulo>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetRolesByModuloId(moduloId.ToString()).ToList();
                }

                List<RolesModuloDC> retValue = new List<RolesModuloDC>();
                result.ForEach(p => retValue.Add(RolesModuloMap.Map<RolesModulo, RolesModuloDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ModuloRolDC> EditRol(ModuloRolDC modulo, string username)
        {
            try
            {
                ModuloRol moduloRol = null;
                using (AUDEntities db = new AUDEntities())
                {
                    moduloRol = await db.ModuloRol.FindAsync(modulo.IdModulo, modulo.IdRol);
                    if (moduloRol != null)
                    {
                        //Si la asignación ya existia previamente
                        moduloRol.Activo = modulo.Activo;
                        moduloRol.UsuarioMod = username;
                        moduloRol.FechaMod = DateTime.Now;
                    }
                    else
                    {
                        moduloRol = new ModuloRol
                        {
                            IdModulo = modulo.IdModulo,
                            IdRol = modulo.IdRol,
                            Activo = modulo.Activo,
                            UsuarioReg = username,
                            FechaReg = DateTime.Now,
                            UsuarioMod = username,
                            FechaMod = DateTime.Now
                        };
                        db.ModuloRol.Add(moduloRol);
                    }
                    await db.SaveChangesAsync(username);
                }

                return ModuloRolMap.Map<ModuloRol, ModuloRolDC>(moduloRol);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<ModuloDC> GetByUserID(string id)
        {
            try
            {
                List<Modulo> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetModulosByUserId(id).ToList();
                }
                List<ModuloDC> retValue = new List<ModuloDC>();
                result.ForEach(p => retValue.Add(ModuloMap.Map<Modulo, ModuloDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
