using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.Security.OAuth;
using SNS.SSO.DAL.Model;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SNS.SSO.BLL.Context
{
    public class ApplicationUser : IdentityUser
    {
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            ClaimsIdentity identity = new ClaimsIdentity(OAuthDefaults.AuthenticationType);
            identity.AddClaim(new Claim(ClaimTypes.Name, userIdentity.GetUserName()));
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, userIdentity.GetUserId()));

            List<AspNetPermissions> Permissions = new List<AspNetPermissions>();
            using (SSOEntities db = new SSOEntities())
            {
                Permissions = db.GetPermisionsByUserId(userIdentity.GetUserId()).ToList();
            }
            Permissions.ForEach(p => userIdentity.AddClaim(new Claim("Permission", p.Name)));

            return userIdentity;
        }

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager, string authenticationType)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, authenticationType);
            List<AspNetPermissions> Permissions = new List<AspNetPermissions>();
            using (SSOEntities db = new SSOEntities())
            {
                Permissions = db.GetPermisionsByUserId(userIdentity.GetUserId()).ToList();
            }
            Permissions.ForEach(p => userIdentity.AddClaim(new Claim("Permission", p.Name)));

            return userIdentity;
        }

        public bool EnabledAD { get; set; }

        public string RegisterType { get { return EnabledAD ? "Interno" : "Externo"; } }
    }
}
