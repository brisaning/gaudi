using AutoMapper;
using log4net;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Enums;
using SNS.AUD.DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.Adapters
{
    public class CfgConjuntoDatosAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgConjuntoDatosAd));
        protected static CfgConjuntoDatosAd objControl = null;
        protected static IMapper Map = null;
        public CfgConjuntoDatosAd()
        {
            MapperConfiguration CfgConjuntoDatosConfig = new MapperConfiguration(cfg => cfg.CreateMap<CfgConjuntoDatos, CfgConjuntoDatosDC>());
            Map = CfgConjuntoDatosConfig.CreateMapper();
        }
        public static CfgConjuntoDatosAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgConjuntoDatosAd();
                return objControl;
            }
        }
        public async Task<List<CfgConjuntoDatosDC>> GetList()
        {
            try
            {
                List<CfgConjuntoDatos> result = new List<CfgConjuntoDatos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgConjuntoDatos.ToListAsync();
                }

                List<CfgConjuntoDatosDC> retValue = new List<CfgConjuntoDatosDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgConjuntoDatos, CfgConjuntoDatosDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CfgConjuntoDatosDC>> GetList(Guid idCfgCriterio)
        {
            try
            {
                List<CfgConjuntoDatos> result = new List<CfgConjuntoDatos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgConjuntoDatos.Where(p => p.IdCfgCriterio == idCfgCriterio).OrderBy(p => p.Orden).ToListAsync();
                }

                List<CfgConjuntoDatosDC> retValue = new List<CfgConjuntoDatosDC>();
                result.ForEach(p => retValue.Add(Map.Map<CfgConjuntoDatos, CfgConjuntoDatosDC>(p)));

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<List<CfgConjuntoDatosDC>> GetPlantillas()
        {
            try
            {
                List<CfgConjuntoDatos> result = new List<CfgConjuntoDatos>();
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgConjuntoDatos.Include(p => p.CfgCriterio).Where(p => p.Muestra == true && p.Activo == true && p.CfgCriterio.Activo == true)
                        .OrderBy(p => p.CfgCriterio.Orden).ThenBy(p => p.Orden).ToListAsync();
                }

                List<CfgConjuntoDatosDC> retValue = new List<CfgConjuntoDatosDC>();
                result.ForEach(p =>
                {
                    CfgConjuntoDatosDC reg = Map.Map<CfgConjuntoDatosDC>(p);
                    reg.OrdenCriterio = p.CfgCriterio.Orden;
                    reg.Criterio = p.CfgCriterio.Nombre;
                    retValue.Add(reg);
                });

                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgConjuntoDatosDC> GetById(Guid id)
        {
            try
            {
                CfgConjuntoDatos result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.CfgConjuntoDatos.FindAsync(id);
                }
                return Map.Map<CfgConjuntoDatos, CfgConjuntoDatosDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgConjuntoDatosDC> Add(CfgConjuntoDatosDC cfgConjuntoDatos, string username)
        {
            try
            {
                CfgConjuntoDatos toAdd = new CfgConjuntoDatos()
                {
                    Id = cfgConjuntoDatos.Id = Guid.NewGuid(),
                    IdCfgCriterio = cfgConjuntoDatos.IdCfgCriterio,
                    Nombre = cfgConjuntoDatos.Nombre,
                    Descripcion = cfgConjuntoDatos.Descripcion,
                    Orden = cfgConjuntoDatos.Orden,
                    Plantilla = cfgConjuntoDatos.Plantilla,
                    Muestra = cfgConjuntoDatos.Muestra,
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    db.CfgConjuntoDatos.Add(toAdd);
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<CfgConjuntoDatos, CfgConjuntoDatosDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<CfgConjuntoDatosDC> Update(CfgConjuntoDatosDC cfgConjuntoDatos, string username)
        {
            try
            {
                CfgConjuntoDatos toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.CfgConjuntoDatos.FindAsync(cfgConjuntoDatos.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.IdCfgCriterio = cfgConjuntoDatos.IdCfgCriterio;
                    toUpdate.Nombre = cfgConjuntoDatos.Nombre;
                    toUpdate.Descripcion = cfgConjuntoDatos.Descripcion;
                    toUpdate.Orden = cfgConjuntoDatos.Orden;
                    toUpdate.Plantilla = cfgConjuntoDatos.Plantilla;
                    toUpdate.Muestra = cfgConjuntoDatos.Muestra;
                    toUpdate.Activo = true;
                    toUpdate.Activo = cfgConjuntoDatos.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<CfgConjuntoDatos, CfgConjuntoDatosDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public object SetValor(string value, ETipoDato type)
        {
            switch (type)
            {
                case ETipoDato.Fecha:
                    DateTime? dt = null;
                    if (string.IsNullOrEmpty(value))
                        return dt;
                    return DateTime.ParseExact(value, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                case ETipoDato.FechaHora:
                    DateTime? fh = null;
                    if (string.IsNullOrEmpty(value))
                        return fh;
                    return DateTime.ParseExact(value, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                case ETipoDato.Formula:
                case ETipoDato.Numero:
                    int? i = null;
                    if (string.IsNullOrEmpty(value))
                        return i;
                    return int.Parse(value);
                default:
                    return value;
            }
        }
    }
}
