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
    public class MenuAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(MenuAd));
        protected static MenuAd objControl = null;
        protected static IMapper MenuMap = null;
        protected static IMapper MenuRolMap = null;
        protected static IMapper RolMenuMap = null;
        public MenuAd()
        {
            MapperConfiguration ModuloConfig = new MapperConfiguration(cfg => cfg.CreateMap<Menu, MenuDC>());
            MenuMap = ModuloConfig.CreateMapper();
            MapperConfiguration ModuloRolConfig = new MapperConfiguration(cfg => cfg.CreateMap<MenuRol, MenuRolDC>());
            MenuRolMap = ModuloRolConfig.CreateMapper();
            MapperConfiguration RolMenuMapConfig = new MapperConfiguration(cfg => cfg.CreateMap<RolesMenu, RolesMenuDC>());
            RolMenuMap = RolMenuMapConfig.CreateMapper();
        }
        public static MenuAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new MenuAd();
                return objControl;
            }
        }
        public async Task<List<MenuDC>> GetList()
        {
            try
            {
                List<Menu> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Menu.Include(p => p.MenuPadre).ToListAsync();
                }

                List<MenuDC> retValue = new List<MenuDC>();
                result.ForEach(p =>
                {
                    MenuDC m = MenuMap.Map<Menu, MenuDC>(p);
                    m.MenuPadre = p.MenuPadre.Nombre;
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
        public async Task<List<MenuDC>> GetList(Guid idModulo)
        {
            try
            {
                List<Menu> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Menu.Include(p => p.MenuPadre).Where(p => p.IdModulo == idModulo).OrderBy(p => p.Nombre).ToListAsync();
                }

                List<MenuDC> retValue = new List<MenuDC>();
                result.ForEach(p =>
                {
                    MenuDC m = MenuMap.Map<Menu, MenuDC>(p);
                    m.MenuPadre = p.MenuPadre != null ? p.MenuPadre.Nombre : "";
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
        public async Task<MenuDC> GetById(Guid id)
        {
            try
            {
                Menu result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Menu.FindAsync(id);
                }

                return MenuMap.Map<Menu, MenuDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<MenuDC> Add(MenuDC Menu, string username)
        {
            try
            {
                Menu toAdd = new Menu
                {
                    Id = Guid.NewGuid(),
                    IdModulo = Menu.IdModulo,
                    Nombre = Menu.Nombre,
                    Icono = Menu.Icono,
                    IdMenuPadre = Menu.IdMenuPadre,
                    Accion = Menu.Accion,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.Menu.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return MenuMap.Map<Menu, MenuDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<MenuDC> Update(MenuDC Menu, string username)
        {
            try
            {
                Menu toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Menu.FindAsync(Menu.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Nombre = Menu.Nombre;
                    toUpdate.Icono = Menu.Icono;
                    toUpdate.Accion = Menu.Accion;
                    toUpdate.Activo = Menu.Activo;
                    toUpdate.IdMenuPadre = Menu.IdMenuPadre;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return MenuMap.Map<Menu, MenuDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<RolesMenuDC> GetRoles(Guid menuId)
        {
            try
            {
                List<RolesMenu> result = new List<RolesMenu>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetRolesByMenuId(menuId.ToString()).ToList();
                }

                List<RolesMenuDC> retValue = new List<RolesMenuDC>();
                result.ForEach(p => retValue.Add(RolMenuMap.Map<RolesMenu, RolesMenuDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<MenuRolDC> EditRol(MenuRolDC model, string username)
        {
            try
            {
                MenuRol menuRol = null;
                using (AUDEntities db = new AUDEntities())
                {
                    menuRol = await db.MenuRol.FindAsync(model.IdMenu, model.IdRol);
                    if (menuRol != null)
                    {
                        //Si la asignación ya existia previamente
                        menuRol.Activo = model.Activo;
                        menuRol.UsuarioMod = username;
                        menuRol.FechaMod = DateTime.Now;
                    }
                    else
                    {
                        menuRol = new MenuRol
                        {
                            IdMenu = model.IdMenu,
                            IdRol = model.IdRol,
                            Activo = model.Activo,
                            UsuarioReg = username,
                            FechaReg = DateTime.Now,
                            UsuarioMod = username,
                            FechaMod = DateTime.Now
                        };
                        db.MenuRol.Add(menuRol);
                    }
                    await db.SaveChangesAsync(username);
                }

                return MenuRolMap.Map<MenuRol, MenuRolDC>(menuRol);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<MenuDC> GetByUserId(Guid idModulo, string idUser)
        {
            try
            {
                List<Menu> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetMenusByModuloUserId(idModulo.ToString(), idUser).OrderBy(p => p.Nombre).ToList();
                }

                List<MenuDC> retValue = new List<MenuDC>();
                result.ForEach(p => retValue.Add(MenuMap.Map<Menu, MenuDC>(p)));

                List<MenuDC> menu = new List<MenuDC>();
                menu = retValue.Where(p => p.IdMenuPadre == null).ToList();
                foreach (MenuDC parent in menu)
                {
                    parent.SubMenu = new List<MenuDC>();
                    parent.SubMenu = retValue.Where(p => p.IdMenuPadre == parent.Id).OrderBy(p => p.Nombre).ToList();
                }
                return menu;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
