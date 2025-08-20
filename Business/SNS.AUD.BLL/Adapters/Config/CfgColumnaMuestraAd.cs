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
    public class CfgColumnaMuestraAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgColumnaMuestraAd));
        protected static CfgColumnaMuestraAd objControl = null;
        protected static IMapper Map = null;
        public CfgColumnaMuestraAd()
        {
            MapperConfiguration CfgColumnaMuestraConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgColumnaMuestra, CfgColumnaMuestraDC>());
            Map = CfgColumnaMuestraConfig.CreateMapper();
        }
        public static CfgColumnaMuestraAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgColumnaMuestraAd();
                return objControl;
            }
        }
        public async Task<List<CfgColumnaMuestraDC>> GetList()
        {
            try
            {
                List<CfgColumnaMuestra> result = new List<CfgColumnaMuestra>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgColumnaMuestra.Include(p => p.CfgColumna).OrderBy(p => p.CfgColumna.Orden).ToListAsync();
                }

                List<CfgColumnaMuestraDC> retValue = new List<CfgColumnaMuestraDC>();
                result.ForEach(p =>
                {
                    CfgColumnaMuestraDC m = Map.Map<CfgColumnaMuestra, CfgColumnaMuestraDC>(p);
                    m.Orden = p.CfgColumna.Orden;
                    m.CfgColumna = p.CfgColumna.Nombre;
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
        public async Task<List<CfgColumnaMuestraDC>> GetList(Guid id)
        {
            try
            {
                List<CfgColumnaMuestra> result = new List<CfgColumnaMuestra>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgColumnaMuestra.Include(p => p.CfgColumna).Where(p => p.IdCfgConjuntoDatos == id && p.Activo == true).OrderBy(p => p.CfgColumna.Orden).ToListAsync();
                }

                List<CfgColumnaMuestraDC> retValue = new List<CfgColumnaMuestraDC>();
                result.ForEach(p =>
                {
                    CfgColumnaMuestraDC m = Map.Map<CfgColumnaMuestra, CfgColumnaMuestraDC>(p);
                    m.Orden = p.CfgColumna.Orden;
                    m.CfgColumna = p.CfgColumna.Nombre;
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
        public async Task<CfgColumnaMuestraDC> GetById(Guid id, Guid idCfgColumna)
        {
            try
            {
                CfgColumnaMuestra result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgColumnaMuestra.FindAsync(id, idCfgColumna);
                }
                return Map.Map<CfgColumnaMuestra, CfgColumnaMuestraDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgColumnaMuestraDC> Add(CfgColumnaMuestraDC model, string username)
        {
            try
            {
                CfgColumnaMuestra toAdd = new CfgColumnaMuestra()
                {
                    IdCfgConjuntoDatos = model.IdCfgConjuntoDatos,
                    IdCfgColumna = model.IdCfgColumna,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {

                    db.CfgColumnaMuestra.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgColumnaMuestra, CfgColumnaMuestraDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgColumnaMuestraDC> Update(CfgColumnaMuestraDC model, string username)
        {
            try
            {
                CfgColumnaMuestra toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgColumnaMuestra.FindAsync(model.IdCfgConjuntoDatos, model.IdCfgColumna);
                    if (toUpdate == null)
                        throw new InvalidOperationException();
                    toUpdate.IdCfgConjuntoDatos = model.IdCfgConjuntoDatos;
                    toUpdate.IdCfgColumna = model.IdCfgColumna;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgColumnaMuestra, CfgColumnaMuestraDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
