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
    public class CfgColumnaAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgColumnaAd));
        protected static CfgColumnaAd objControl = null;
        protected static IMapper Map = null;
        public CfgColumnaAd()
        {
            MapperConfiguration CfgColumnaConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgColumna, CfgColumnaDC>());
            Map = CfgColumnaConfig.CreateMapper();
        }
        public static CfgColumnaAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgColumnaAd();
                return objControl;
            }
        }
        public async Task<List<CfgColumnaDC>> GetList()
        {
            try
            {
                List<CfgColumna> result = new List<CfgColumna>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgColumna.Include(p => p.CfgTipoDato).ToListAsync();
                }

                List<CfgColumnaDC> retValue = new List<CfgColumnaDC>();
                result.ForEach(p =>
                {
                    CfgColumnaDC m = Map.Map<CfgColumna, CfgColumnaDC>(p);
                    m.TipoDato = p.CfgTipoDato.Nombre;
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
        public async Task<List<CfgColumnaDC>> GetList(Guid idCfgConjuntoDatos)
        {
            try
            {
                List<CfgColumna> result = new List<CfgColumna>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgColumna.Include(p => p.CfgTipoDato).Where(p => p.IdCfgConjuntoDatos == idCfgConjuntoDatos).OrderBy(p => p.Orden).ToListAsync();
                }

                List<CfgColumnaDC> retValue = new List<CfgColumnaDC>();
                result.ForEach(p =>
                {
                    CfgColumnaDC m = Map.Map<CfgColumna, CfgColumnaDC>(p);
                    m.TipoDato = p.CfgTipoDato.Nombre;
                    m.ETipoDato = (ETipoDato)p.CfgTipoDato.Enum;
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
        public async Task<int> Count(Guid id)
        {
            try
            {
                using (AUDEntities db = new AUDEntities())
                {
                    return await db.CfgColumna.Where(p => p.IdCfgConjuntoDatos == id).CountAsync();
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<CfgColumnaDC> GetById(Guid id)
        {
            try
            {
                CfgColumna result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgColumna.FindAsync(id);
                }
                return Map.Map<CfgColumna, CfgColumnaDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgColumnaDC> Add(CfgColumnaDC model, string username)
        {
            try
            {
                CfgColumna toAdd = new CfgColumna()
                {
                    Id = Guid.NewGuid(),
                    IdCfgConjuntoDatos = model.IdCfgConjuntoDatos,
                    IdCfgTipoDato = model.IdCfgTipoDato,
                    Nombre = model.Nombre,
                    Ayuda = model.Ayuda,
                    Formula = model.Formula,
                    Orden = model.Orden,
                    Editable = model.Editable,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgColumna.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgColumna, CfgColumnaDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgColumnaDC> Update(CfgColumnaDC model, string username)
        {
            try
            {
                CfgColumna toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgColumna.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdCfgTipoDato = model.IdCfgTipoDato;
                    toUpdate.Nombre = model.Nombre;
                    toUpdate.Ayuda = model.Ayuda;
                    toUpdate.Formula = model.Formula;
                    toUpdate.Orden = model.Orden;
                    toUpdate.Editable = model.Editable;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgColumna, CfgColumnaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
