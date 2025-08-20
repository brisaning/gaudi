using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Threading.Tasks;

namespace SNS.AUD.DAL.Model
{
    public partial class AUDEntities
    {
        private static List<Type> GetExcludedAudit()
        {
            List<Type> excludeEntities = new List<Type>();
            excludeEntities.Add(typeof(LogAcceso));
            excludeEntities.Add(typeof(LogAuditoria));
            return excludeEntities;
        }
        public override int SaveChanges()
        {
            throw new InvalidOperationException();
        }
        public int SaveChanges(String UserName)
        {
            foreach (var ent in ChangeTracker.Entries().Where(p => p.State == System.Data.Entity.EntityState.Added || p.State == System.Data.Entity.EntityState.Deleted || p.State == System.Data.Entity.EntityState.Modified))
            {
                if (!GetExcludedAudit().Contains(ent.Entity.GetType()))
                {
                    LogAuditoria.Add(GetAuditRecordsForChange(ent, UserName));
                }
            }
            return base.SaveChanges();
        }
        public override async Task<int> SaveChangesAsync()
        {
            return await SaveChangesAsync("Anónimo");
        }
        public async Task<int> SaveChangesAsync(String userName)
        {
            foreach (var ent in ChangeTracker.Entries().Where(p => p.State == System.Data.Entity.EntityState.Added || p.State == System.Data.Entity.EntityState.Deleted || p.State == System.Data.Entity.EntityState.Modified))
            {
                if (!GetExcludedAudit().Contains(ent.Entity.GetType()))
                {
                    LogAuditoria.Add(GetAuditRecordsForChange(ent, userName));
                }
            }
            return await base.SaveChangesAsync();
        }
        /// <summary>
        /// Obtiene la información de auditoria de los registros entitites
        /// </summary>
        /// <param name="dbEntry"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        private LogAuditoria GetAuditRecordsForChange(DbEntityEntry dbEntry, String userName)
        {
            LogAuditoria Log = new LogAuditoria();
            Log.Id = Guid.NewGuid();
            Log.Usuario = userName;
            Log.FechaRegistro = DateTime.Now;
            Log.Entidad = ObjectContext.GetObjectType(dbEntry.Entity.GetType()).Name;

            String KeyColumn = "Id";
            if (Log.Entidad == "ModuloRol") KeyColumn = "IdModulo";
            if (Log.Entidad == "MenuRol") KeyColumn = "IdMenu";
            if (Log.Entidad == "CfgCriterioBateria") KeyColumn = "IdCfgBateria";
            if (Log.Entidad == "CfgColumnaMuestra") KeyColumn = "IdCfgConjuntoDatos";
            if (Log.Entidad == "EvalConjunto") KeyColumn = "IdConjuntoDatos";
            if (Log.Entidad == "Muestra") KeyColumn = "IdConjuntoDatos";            

            if (dbEntry.State == EntityState.Deleted)
                Log.IdEntidad = dbEntry.OriginalValues.GetValue<Guid>(KeyColumn);
            else
                Log.IdEntidad = dbEntry.CurrentValues.GetValue<Guid>(KeyColumn);

            switch (dbEntry.State)
            {
                case EntityState.Added:
                    Log.Accion = "Creación";
                    foreach (String PropertyName in dbEntry.CurrentValues.PropertyNames)
                    {
                        String CurrentValue = dbEntry.CurrentValues.GetValue<object>(PropertyName) != null ? dbEntry.CurrentValues.GetValue<object>(PropertyName).ToString() : "";
                        Log.ValorNuevo += "[" + PropertyName + ":" + CurrentValue + "]";
                    }
                    break;
                case EntityState.Modified:
                    Log.Accion = "Actualización";
                    dbEntry.OriginalValues.SetValues(dbEntry.GetDatabaseValues());
                    foreach (String PropertyName in dbEntry.CurrentValues.PropertyNames)
                    {
                        if (!Equals(dbEntry.CurrentValues.GetValue<object>(PropertyName), dbEntry.OriginalValues.GetValue<object>(PropertyName)))
                        {

                            String CurrentValue = dbEntry.CurrentValues.GetValue<object>(PropertyName) != null ? dbEntry.CurrentValues.GetValue<object>(PropertyName).ToString() : "";
                            String OriginalValue = dbEntry.OriginalValues.GetValue<object>(PropertyName) != null ? dbEntry.OriginalValues.GetValue<object>(PropertyName).ToString() : "";

                            Log.ValorNuevo += "[" + PropertyName + ":" + CurrentValue + "]";
                            Log.ValorOriginal += "[" + PropertyName + ":" + OriginalValue + "]";
                        }
                    }
                    break;
                case EntityState.Deleted:
                    Log.Accion = "Eliminación";
                    foreach (String PropertyName in dbEntry.OriginalValues.PropertyNames)
                    {
                        Log.ValorOriginal += "[" + PropertyName + ":" + dbEntry.OriginalValues.GetValue<object>(PropertyName).ToString() + "]";
                    }
                    break;
            }

            Log.ValorNuevo = string.IsNullOrEmpty(Log.ValorNuevo) ? "-" : Log.ValorNuevo;
            Log.ValorOriginal = string.IsNullOrEmpty(Log.ValorOriginal) ? "-" : Log.ValorOriginal;
            return Log;
        }


    }
}
