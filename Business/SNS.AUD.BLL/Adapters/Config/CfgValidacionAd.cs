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
    public class CfgValidacionAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgValidacionAd));
        protected static CfgValidacionAd objControl = null;
        protected static IMapper Map = null;
        public CfgValidacionAd()
        {
            MapperConfiguration CfgValidacionConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgValidacion, CfgValidacionDC>());
            Map = CfgValidacionConfig.CreateMapper();
        }
        public static CfgValidacionAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgValidacionAd();
                return objControl;
            }
        }
        public async Task<List<CfgValidacionDC>> GetList()
        {
            try
            {
                List<CfgValidacion> result = new List<CfgValidacion>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgValidacion.ToListAsync();
                }

                List<CfgValidacionDC> retValue = new List<CfgValidacionDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgValidacion, CfgValidacionDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CfgValidacionDC>> GetList(Guid id)
        {
            try
            {
                List<CfgValidacion> result = new List<CfgValidacion>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgValidacion.Include(p => p.CfgColumna).Where(p => p.IdCfgConjuntoDatos == id).OrderBy(p => p.Nombre).ToListAsync();
                }

                List<CfgValidacionDC> retValue = new List<CfgValidacionDC>();
                result.ForEach(p =>
                {
                    CfgValidacionDC m = Map.Map<CfgValidacion, CfgValidacionDC>(p);
                    m.ColDestino = p.CfgColumna.Nombre;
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
        public async Task<CfgValidacionDC> GetById(Guid id)
        {
            try
            {
                CfgValidacion result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgValidacion.FindAsync(id);
                }
                return Map.Map<CfgValidacion, CfgValidacionDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgValidacionDC> Add(CfgValidacionDC model, string username)
        {
            try
            {
                CfgValidacion toAdd = new CfgValidacion()
                {
                    Id = Guid.NewGuid(),
                    IdCfgConjuntoDatos = model.IdCfgConjuntoDatos,
                    IdCfgColDestino = model.IdCfgColDestino,
                    Tipo = (int)model.Enum,
                    Nombre = model.Nombre,
                    Formula = model.Formula,
                    Valor = model.Valor,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgValidacion.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgValidacion, CfgValidacionDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgValidacionDC> Update(CfgValidacionDC model, string username)
        {
            try
            {
                CfgValidacion toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgValidacion.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdCfgColDestino = model.IdCfgColDestino;
                    toUpdate.Tipo = (int)model.Enum;
                    toUpdate.Nombre = model.Nombre;
                    toUpdate.Formula = model.Formula;
                    toUpdate.Valor = model.Valor;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgValidacion, CfgValidacionDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public List<string> GetOperatorList()
        {
            return new List<string>() {
                "=",
                "!=",
                "<",
                "<=",
                ">",
                ">="
            };
        }

    }
}
