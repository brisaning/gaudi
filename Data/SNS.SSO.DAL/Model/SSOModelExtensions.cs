using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SNS.SSO.DAL.Model
{
    public partial class SSOEntities
    {
        private static List<Type> GetExcludedAudit()
        {
            List<Type> excludeEntities = new List<Type>();
            return excludeEntities;
        }
        public override int SaveChanges()
        {
            throw new InvalidOperationException("Usuario inválido");
        }
        public int SaveChanges(String UserName)
        {
            return base.SaveChanges();
        }
        public override async Task<int> SaveChangesAsync()
        {
            throw new InvalidOperationException("Usuario inválido");
        }
        public async Task<int> SaveChangesAsync(String userName)
        {
            return await base.SaveChangesAsync();
        }
    }
}

