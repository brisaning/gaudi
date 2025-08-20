using AutoMapper;
using log4net;
using Microsoft.AspNet.Identity.EntityFramework;
using SNS.SSO.BLL.Context;
using SNS.SSO.BLL.DataContracts;
using SNS.SSO.BLL.Model;
using SNS.SSO.DAL.Model;
using SNS.Utils.ActiveDirectory;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SNS.SSO.BLL.Adapters
{

    public class AspNetUserAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(AspNetUserAd));
        protected static AspNetUserAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper MapUser = null;
        protected static IMapper MapUserRol = null;
        protected static IMapper MapUserVigilado = null;

        public AspNetUserAd()
        {
            MapperConfiguration ApplicationUserConfig = new MapperConfiguration(cfg => cfg.CreateMap<ApplicationUser, AspNetUsersDC>());
            Map = ApplicationUserConfig.CreateMapper();
            MapperConfiguration AspNetUsersConfig = new MapperConfiguration(cfg => cfg.CreateMap<AspNetUsers, AspNetUsersDC>());
            MapUser = AspNetUsersConfig.CreateMapper();
            MapperConfiguration UserRolConfig = new MapperConfiguration(cfg => cfg.CreateMap<UserRol, UserRolDC>());
            MapUserRol = UserRolConfig.CreateMapper();
            MapperConfiguration UserVigiladoConfig = new MapperConfiguration(cfg => cfg.CreateMap<GnVigiladoUsuario, GnVigiladoUsuarioDC>());
            MapUserVigilado = UserVigiladoConfig.CreateMapper();
        }
        public static AspNetUserAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new AspNetUserAd();
                return objControl;
            }
        }
        public async Task<List<AspNetUsersDC>> GetList()
        {
            try
            {
                List<AspNetUsers> result = new List<AspNetUsers>();
                using (SSOEntities db = new SSOEntities())
                {
                    result = await db.AspNetUsers.ToListAsync();
                }

                List<AspNetUsersDC> retValue = new List<AspNetUsersDC>();
                result.ForEach(p => retValue.Add(MapUser.Map<AspNetUsers, AspNetUsersDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<AspNetUsersDC> GetById(string id)
        {
            try
            {
                AspNetUsers result = null;
                using (SSOEntities db = new SSOEntities())
                {
                    result = await db.AspNetUsers.FindAsync(id);
                }

                AspNetUsersDC retValue = MapUser.Map<AspNetUsers, AspNetUsersDC>(result);
                retValue.Activo = !result.LockoutEndDateUtc.HasValue;
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public List<UserRolDC> GetRoles(string userId)
        {
            try
            {
                List<UserRol> result = null;
                using (SSOEntities db = new SSOEntities())
                {
                    result = db.GetRolesByUserId(userId).ToList();
                }

                List<UserRolDC> retValue = new List<UserRolDC>();
                result.ForEach(p => retValue.Add(MapUserRol.Map<UserRol, UserRolDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<UserRolDC> EditRol(UserRolDC model, string userName)
        {
            try
            {
                using (SSOEntities db = new SSOEntities())
                {
                    AspNetUsers user = await db.AspNetUsers.Include(p => p.AspNetRoles).FirstOrDefaultAsync(p => p.Id == model.UserId);

                    if (model.Activo.Value)
                    {
                        AspNetRoles rol = await db.AspNetRoles.FindAsync(model.Id);
                        user.AspNetRoles.Add(rol);

                    }
                    else
                    {
                        AspNetRoles r = user.AspNetRoles.FirstOrDefault(p => p.Id == model.Id);
                        if (r != null)
                            user.AspNetRoles.Remove(r);
                    }

                    await db.SaveChangesAsync(userName);
                }

                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public GnVigiladoUsuarioDC EditVigilado(GnVigiladoUsuarioDC model, string userName)
        {
            try
            {
                GnVigiladoUsuarioDC retValue = null;
                using (SSOEntities db = new SSOEntities())
                {
                    List<GnVigiladoUsuario> result = db.UpdateUserVigilado(model.IdAspNetUsers, model.IdGnVigilado.ToString(), model.Activo).ToList();
                    if (0 < result.Count)
                        retValue = MapUserVigilado.Map<GnVigiladoUsuario, GnVigiladoUsuarioDC>(result.FirstOrDefault());
                }

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        #region Registro
        public async Task<AspNetUsersDC> AddInterno(RegistryDC model, string path, string username)
        {
            try
            {
                AspNetUsersDC retValue = new AspNetUsersDC();
                using (ApplicationUserManager UserManager = ApplicationUserManager.GetDefault(path))
                {
                    ADMethods ActiveDirectory = new ADMethods();
                    UserPrincipal User = ActiveDirectory.GetUser(model.UserName);
                    if (User == null)
                    {
                        throw new InvalidOperationException("No se encontro Usuario: " + model.UserName);
                    }
                    else
                    {
                        model.Email = User.EmailAddress;
                        ApplicationUser appUser = new ApplicationUser { UserName = model.UserName, Email = User.EmailAddress, EnabledAD = true };
                        var result = await UserManager.CreateAsync(appUser);

                        if (result.Succeeded)
                        {
                            var CreatedUser = await UserManager.FindByEmailAsync(appUser.Email);
                            await VerifyEmail(new VerifyEmailDC() { Id = CreatedUser.Id, CallBackUrl = model.CallBackUrl }, path, username);

                            return Map.Map(CreatedUser, retValue);
                        }

                        throw new InvalidOperationException(string.Join("<br/>", result.Errors));
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<AspNetUsersDC> AddExterno(RegistryDC model, string path, string username)
        {
            try
            {
                AspNetUsersDC retValue = new AspNetUsersDC();
                var user = new ApplicationUser { UserName = model.UserName, Email = model.Email, EnabledAD = false };
                using (ApplicationUserManager UserManager = ApplicationUserManager.GetDefault(path))
                {

                    string Password = CreateFullPassword();
                    var result = await UserManager.CreateAsync(user, Password);
                    if (result.Succeeded)
                    {
                        await VerifyEmail(new VerifyEmailDC() { Id = user.Id, CallBackUrl = model.CallBackUrl }, path, username);
                        return Map.Map(user, retValue);
                    }
                    throw new InvalidOperationException(string.Join("<br/>", result.Errors));
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        #endregion
        #region Account Methods
        public async Task VerifyEmail(VerifyEmailDC model, string path, string username)
        {
            using (ApplicationUserManager UserManager = ApplicationUserManager.GetDefault(path))
            {
                string code = await UserManager.GenerateEmailConfirmationTokenAsync(model.Id);
                model.CallBackUrl = model.CallBackUrl.Replace("[userId]", HttpUtility.UrlEncode(model.Id)).Replace("[code]", HttpUtility.UrlEncode(code));
                await UserManager.SendEmailAsync(model.Id, "Confirmación registro", "Por favor confirmar su registro en el siguiente Link: <a href=\"" + model.CallBackUrl + "\">Confirmar Email</a><br/>");
            }
        }
        public async Task<List<string>> ConfirmEmail(string userId, string code)
        {
            using (ApplicationUserManager UserManager = ApplicationUserManager.GetDefault(""))
            {
                var result = await UserManager.ConfirmEmailAsync(userId, code);
                return result.Succeeded ? null : result.Errors.ToList();
            }
        }
        public async Task ResetPassword(string email, string callBackUrl, string path)
        {
            using (ApplicationUserManager UserManager = ApplicationUserManager.GetDefault(path))
            {
                var user = await UserManager.FindByEmailAsync(email);
                if (user != null && await UserManager.IsEmailConfirmedAsync(user.Id))
                {
                    string code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                    callBackUrl = callBackUrl.Replace("[userId]", HttpUtility.UrlEncode(user.Id)).Replace("[code]", HttpUtility.UrlEncode(code));
                    await UserManager.SendEmailAsync(user.Id, "Restablecer contraseña", "Para restablecer la contraseña, haga clic <a href=\"" + callBackUrl + "\">aquí</a>");
                }
            }
        }
        public async Task<List<string>> ResetPassword(ResetPasswordViewModel model)
        {
            using (ApplicationUserManager UserManager = ApplicationUserManager.GetDefault(""))
            {
                var user = await UserManager.FindByIdAsync(model.UserId);
                if (user != null && await UserManager.IsEmailConfirmedAsync(user.Id))
                {
                    var result = await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
                    return result.Succeeded ? null : result.Errors.ToList();
                }

                return new List<string>() { "Usuario no verificado" };
            }
        }
        #endregion
        public async Task<AspNetUsersDC> Update(AspNetUsersDC model, string username)
        {
            try
            {
                AspNetUsers toUpdate = null;
                using (SSOEntities db = new SSOEntities())
                {
                    toUpdate = await db.AspNetUsers.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.UserName = model.UserName;
                    toUpdate.Email = model.Email;
                    //if (model.EmailConfirmed) { toUpdate.EmailConfirmed = true; }
                    //else { toUpdate.EmailConfirmed = false; }

                    if (model.Activo)
                    { 
                        toUpdate.LockoutEndDateUtc = null;
                        //toUpdate.EmailConfirmed = true;
                    }
                    else
                    {
                        toUpdate.LockoutEndDateUtc = DateTime.Today;
                        toUpdate.EmailConfirmed = false;
                    }
                    await db.SaveChangesAsync(username);
                }
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        #region Password
        private string CreateFullPassword()
        {
            String Password = CreatePassword(3, "abcdefghijklmnopqrstuvwxyz");
            Password += CreatePassword(4, "ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            Password += CreatePassword(3, "1234567890");
            Password += CreatePassword(3, "!#$%&/()=?¡*][_-*-+");
            Password = Shuffle(Password);
            return Password;
        }
        private string CreatePassword(int length, string Chars)
        {
            StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            while (0 < length--)
            {
                res.Append(Chars[rnd.Next(Chars.Length)]);
            }
            return res.ToString();
        }
        private string Shuffle(string str)
        {
            char[] array = str.ToCharArray();
            Random rng = new Random();
            int n = array.Length;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                var value = array[k];
                array[k] = array[n];
                array[n] = value;
            }
            return new string(array);
        }
        #endregion
    }

}
