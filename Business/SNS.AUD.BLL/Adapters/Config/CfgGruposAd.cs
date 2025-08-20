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
    public class CfgGruposAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgGruposAd));
        protected static CfgGruposAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper MapGruposDeptos = null;
       
        public CfgGruposAd()
        {
            MapperConfiguration CfgGruposConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgGrupos, CfgGruposDC>());
            Map = CfgGruposConfig.CreateMapper();

            MapperConfiguration CfgGruposDeptosConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgGruposDeptos, CfgGruposDeptosDC>());
            MapGruposDeptos = CfgGruposConfig.CreateMapper();

        }

        public static CfgGruposAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgGruposAd();
                return objControl;
            }
        }

        public async Task<List<CfgGruposDC>> GetList()
        {
            try
            {
                List<CfgGrupos> result = new List<CfgGrupos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgGrupos.OrderBy(p => p.Nombre).ToListAsync();
                }

                List<CfgGruposDC> retValue = new List<CfgGruposDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgGrupos, CfgGruposDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<List<CfgGruposDC>> GetListActivo()
        {
            try
            {
                List<CfgGrupos> result = new List<CfgGrupos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgGrupos.OrderBy(p => p.Nombre).ToListAsync();
                    //result = await db.CfgGrupos.Where(p => p.Id).OrderBy(p => p.Nombre).ToListAsync();
                }

                List<CfgGruposDC> retValue = new List<CfgGruposDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgGrupos, CfgGruposDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgGruposDC> GetById(Guid id)
        {
            try
            {
                CfgGrupos result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgGrupos.FindAsync(id);
                }
                return Map.Map<CfgGrupos, CfgGruposDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgGruposDC> Add(CfgGruposDC CfgGrupos, string username)
        {
            try
            {
                CfgGrupos toAdd = new CfgGrupos()
                {
                    Id = CfgGrupos.Id = Guid.NewGuid(),
                    Nombre = CfgGrupos.Nombre,
                    UsuarioCreacion = username,
                    FechaCreacion = DateTime.Now,
                    UsuarioModificacion = username,
                    FechaModificacion = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgGrupos.Add(toAdd);
                    await db.SaveChangesAsync(username);
                    //var resultinact = db.InactivarGrupos(toAdd.Id);
                }

                return Map.Map<CfgGrupos, CfgGruposDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgGruposDC> Update(CfgGruposDC model, string username)
        {
            try
            {
                CfgGrupos toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgGrupos.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();
                    toUpdate.Nombre = model.Nombre;
                    toUpdate.UsuarioModificacion = username;
                    toUpdate.FechaModificacion = DateTime.Now;

                    await db.SaveChangesAsync(username);
                    //if (toUpdate.Activo)
                    //    db.InactivarGrupos(model.Id);
                }
                return Map.Map<CfgGrupos, CfgGruposDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CfgGruposDeptosDC>> GetGruposDeptosByIdCfgGrupos(Guid id)
        {
            try
            {
                List<CfgGruposDeptos> result = new List<CfgGruposDeptos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgGruposDeptos.Where(e => e.IdCfgGrupos == id).OrderBy(p => p.IdTrDepartamento).ToListAsync();
                }

                List<CfgGruposDeptosDC> retValue = new List<CfgGruposDeptosDC>();
                result.ForEach(p => retValue.Add(MapGruposDeptos.Map<CfgGruposDeptos, CfgGruposDeptosDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgGruposDeptosDC> UpdateGruposDeptos(CfgGruposDeptosDC model, string username)
        {
            try
            {
                CfgGruposDeptos GruposDeptos = null;
                using (AUDEntities db = new AUDEntities())
                {
                    GruposDeptos = await db.CfgGruposDeptos.FindAsync(model.Id);
                    if (GruposDeptos != null)
                    {
                        //Si la asignación ya existia previamente
                        GruposDeptos.Activo = model.Activo;
                        GruposDeptos.UsuarioModificacion = username;
                        GruposDeptos.FechaModificacion = DateTime.Now;
                    }
                    await db.SaveChangesAsync(username);
                }

                return MapGruposDeptos.Map<CfgGruposDeptos, CfgGruposDeptosDC>(GruposDeptos);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }


    }
}
