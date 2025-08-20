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
    public class CfgGruposDeptosAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgGruposDeptosAd));
        protected static CfgGruposDeptosAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper MapGruposDeptos = null;
       
        public CfgGruposDeptosAd()
        {

            MapperConfiguration CfgGruposDeptosConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgGruposDeptos, CfgGruposDeptosDC>().ReverseMap());
            MapGruposDeptos = CfgGruposDeptosConfig.CreateMapper();

        }

        public static CfgGruposDeptosAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgGruposDeptosAd();
                return objControl;
            }
        }

        public async Task<List<CfgGruposDeptosDC>> GetList()
        {
            try
            {
                List<CfgGruposDeptos> result = new List<CfgGruposDeptos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgGruposDeptos.OrderBy(p => p.IdTrDepartamento).ToListAsync();
                }

                List<CfgGruposDeptosDC> retValue = new List<CfgGruposDeptosDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgGruposDeptos, CfgGruposDeptosDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<List<CfgGruposDeptosDC>> GetListActivo()
        {
            try
            {
                List<CfgGruposDeptos> result = new List<CfgGruposDeptos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgGruposDeptos.OrderBy(p => p.IdTrDepartamento).ToListAsync();
                }

                List<CfgGruposDeptosDC> retValue = new List<CfgGruposDeptosDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgGruposDeptos, CfgGruposDeptosDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgGruposDeptosDC> GetById(Guid id)
        {
            try
            {
                CfgGruposDeptos result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgGruposDeptos.FindAsync(id);
                }
                return Map.Map<CfgGruposDeptos, CfgGruposDeptosDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgGruposDeptosDC> Add(CfgGruposDeptosDC CfgGruposDeptos, string username)
        {
            try
            {
                CfgGruposDeptos toAdd = new CfgGruposDeptos()
                {
                    Id = CfgGruposDeptos.Id = Guid.NewGuid(),
                    NombreDepto = CfgGruposDeptos.NombreDepto,
                    UsuarioCreacion = username,
                    FechaCreacion = DateTime.Now,
                    UsuarioModificacion = username,
                    FechaModificacion = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgGruposDeptos.Add(toAdd);
                    await db.SaveChangesAsync(username);
                    //var resultinact = db.InactivarGruposDeptos(toAdd.Id);
                }

                return Map.Map<CfgGruposDeptos, CfgGruposDeptosDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgGruposDeptosDC> Update(CfgGruposDeptosDC model, string username)
        {
            try
            {
                CfgGruposDeptos toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgGruposDeptos.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioModificacion = username;
                    toUpdate.FechaModificacion = DateTime.Now;

                    await db.SaveChangesAsync(username);
                }
                return MapGruposDeptos.Map<CfgGruposDeptos, CfgGruposDeptosDC>(toUpdate);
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
