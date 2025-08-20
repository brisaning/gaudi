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
    public class ColumnaAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(ColumnaAd));
        protected static ColumnaAd objControl = null;
        protected static IMapper Map = null;
        public ColumnaAd()
        {
            MapperConfiguration ColumnaConfig = new MapperConfiguration(cfg => cfg.CreateMap<Columna, ColumnaDC>());
            Map = ColumnaConfig.CreateMapper();
        }
        public static ColumnaAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new ColumnaAd();
                return objControl;
            }
        }
        public async Task<List<ColumnaDC>> GetList()
        {
            try
            {
                List<Columna> result = new List<Columna>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Columna.Include(p => p.CfgTipoDato).ToListAsync();
                }

                List<ColumnaDC> retValue = new List<ColumnaDC>();
                result.ForEach(p =>
                {
                    ColumnaDC m = Map.Map<Columna, ColumnaDC>(p);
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
        public async Task<List<ColumnaDC>> GetList(Guid idConjuntoDatos)
        {
            try
            {
                List<Columna> result = new List<Columna>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Columna.Include(p => p.CfgTipoDato).Where(p => p.IdConjuntoDatos == idConjuntoDatos).OrderBy(p => p.Orden).ToListAsync();
                }

                List<ColumnaDC> retValue = new List<ColumnaDC>();
                result.ForEach(p =>
                {
                    ColumnaDC m = Map.Map<Columna, ColumnaDC>(p);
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
        public async Task<ColumnaDC> GetById(Guid id)
        {
            try
            {
                Columna result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Columna.FindAsync(id);
                }
                return Map.Map<Columna, ColumnaDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ColumnaDC> Add(ColumnaDC model, string username)
        {
            try
            {
                Columna toAdd = new Columna()
                {
                    Id = Guid.NewGuid(),
                    IdConjuntoDatos = model.IdConjuntoDatos,
                    IdCfgTipoDato = model.IdCfgTipoDato,
                    Nombre = model.Nombre,
                    Ayuda = model.Ayuda,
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
                    db.Columna.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<Columna, ColumnaDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<ColumnaDC> Update(ColumnaDC model, string username)
        {
            try
            {
                Columna toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Columna.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdCfgTipoDato = model.IdCfgTipoDato;
                    toUpdate.Nombre = model.Nombre;
                    toUpdate.Ayuda = model.Ayuda;
                    toUpdate.Orden = model.Orden;
                    toUpdate.Editable = model.Editable;
                    toUpdate.Activo = model.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<Columna, ColumnaDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
