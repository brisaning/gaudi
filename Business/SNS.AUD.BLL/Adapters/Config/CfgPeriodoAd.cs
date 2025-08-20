using AutoMapper;
using log4net;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Enums;
using SNS.AUD.DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;


namespace SNS.AUD.BLL.Adapters
{
    public class CfgPeriodoAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgPeriodoAd));
        protected static CfgPeriodoAd objControl = null;
        protected static IMapper Map = null;
        public CfgPeriodoAd()
        {
            MapperConfiguration CfgPeriodoConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgPeriodo, CfgPeriodoDC>());
            Map = CfgPeriodoConfig.CreateMapper();
        }

        public static CfgPeriodoAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgPeriodoAd();
                return objControl;
            }
        }

        public async Task<List<CfgPeriodoDC>> GetList()
        {
            try
            {
                List<CfgPeriodo> result = new List<CfgPeriodo>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgPeriodo.OrderBy(p => p.Nombre).ToListAsync();
                }

                List<CfgPeriodoDC> retValue = new List<CfgPeriodoDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgPeriodo, CfgPeriodoDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<List<CfgPeriodoDC>> GetListActivo()
        {
            try
            {
                List<CfgPeriodo> result = new List<CfgPeriodo>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgPeriodo.Where(p=>p.Activo).OrderBy(p => p.Nombre).ToListAsync();
                }

                List<CfgPeriodoDC> retValue = new List<CfgPeriodoDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgPeriodo, CfgPeriodoDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgPeriodoDC> GetById(Guid id)
        {
            try
            {
                CfgPeriodo result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgPeriodo.FindAsync(id);
                }
                return Map.Map<CfgPeriodo, CfgPeriodoDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgPeriodoDC> Add(CfgPeriodoDC CfgPeriodo, string username)
        {
            try
            {
                CfgPeriodo toAdd = new CfgPeriodo()
                {
                    Id = CfgPeriodo.Id = Guid.NewGuid(),
                    Codigo= (int)CfgPeriodo.Codigo,
                    Nombre = CfgPeriodo.Nombre,
                    FechaInicialCorte= CfgPeriodo.FechaInicialCorte,
                    FechaFinalCorte= CfgPeriodo.FechaFinalCorte,
                    Vigencia= CfgPeriodo.Vigencia,                    
                    Activo = true,
                    Periodicidad = (int)CfgPeriodo.Periodicidad,
                    UsuarioCreacion = username,
                    FechaCreacion = DateTime.Now,
                    UsuarioModificacion = username,
                    FechaModificacion = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgPeriodo.Add(toAdd);
                    await db.SaveChangesAsync(username);
                    var resultinact=db.InactivarPeriodos(toAdd.Id);
                }

                return Map.Map<CfgPeriodo, CfgPeriodoDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgPeriodoDC> Update(CfgPeriodoDC model, string username)
        {
            try
            {
                CfgPeriodo toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgPeriodo.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                        toUpdate.Codigo = (int)model.Codigo;
                        toUpdate.Nombre = model.Nombre;
                        toUpdate.FechaInicialCorte = model.FechaInicialCorte;
                        toUpdate.FechaFinalCorte = model.FechaFinalCorte;
                        toUpdate.Vigencia = model.Vigencia;
                        toUpdate.Activo = model.Activo;
                        toUpdate.Periodicidad =(int)model.Periodicidad;
                        toUpdate.UsuarioModificacion = username;
                        toUpdate.FechaModificacion = DateTime.Now;

                    await db.SaveChangesAsync(username);
                    if (toUpdate.Activo)
                        db.InactivarPeriodos(model.Id);
                }
                return Map.Map<CfgPeriodo, CfgPeriodoDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
