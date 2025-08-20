using AutoMapper;
using log4net;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.Adapters
{
    public class CfgCancelarAuditoriasAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgCancelarAuditoriasAd));
        protected static CfgCancelarAuditoriasAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper VerMap = null;
        public CfgCancelarAuditoriasAd()
        {
            MapperConfiguration CfgPeriodoConfig = new MapperConfiguration(cfg => cfg.CreateMap<Auditoria, AuditoriaSnsDC>());
            Map = CfgPeriodoConfig.CreateMapper();
            MapperConfiguration VerAuditoriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<AuditoriaSNS, AuditoriaSnsDC>());
            VerMap = VerAuditoriaConfig.CreateMapper();
        }

        public static CfgCancelarAuditoriasAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgCancelarAuditoriasAd();
                return objControl;
            }
        }

        public List<AuditoriaSnsDC> GetList()
        {
            try
            {
                List<AuditoriaSNS> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetAuditoriaSNS().ToList();
                }

                List<AuditoriaSnsDC> model = new List<AuditoriaSnsDC>();
                result.ForEach(p => model.Add(VerMap.Map<AuditoriaSNS, AuditoriaSnsDC>(p)));
                return model;

            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public AuditoriaSnsDC GetById(Guid ID)
        {
            try
            {
                AuditoriaSNS result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetAuditoriaSNS().Where(a=>a.Id==ID).FirstOrDefault();
                }

                AuditoriaSnsDC model = new AuditoriaSnsDC();            
                model = VerMap.Map<AuditoriaSNS, AuditoriaSnsDC>(result);
                return model;

            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<AuditoriaSnsDC> Update(AuditoriaSnsDC Auditoria, string username)
        {
            try
            {
                Auditoria toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Auditoria.FindAsync(Auditoria.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Activo = Auditoria.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<Auditoria, AuditoriaSnsDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<AuditoriaSnsDC> UpdateState(AuditoriaSnsDC model, string username)
        {
            try
            {
                AuditoriaDC aud = await AuditoriaAd.Instance.GetById(model.Id);
                // Se pone comentario a la validación ya que el SP restringe la muestra.
                //if (aud.EEstado != Enums.EEstadoAuditoria.Desarrollo)
                //if (aud.EEstado == Enums.EEstadoAuditoria.Cancelada ||
                //    aud.EEstado == Enums.EEstadoAuditoria.CerradaIncumpleC ||
                //    aud.EEstado == Enums.EEstadoAuditoria.CerradaIncumpleD ||
                //    aud.EEstado == Enums.EEstadoAuditoria.CerradaIncumpleV ||
                //    aud.EEstado == Enums.EEstadoAuditoria.Finalizada)
                //    throw new InvalidOperationException("Actualización no permitida");

                Auditoria toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    toUpdate = await db.Auditoria.FindAsync(model.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();
                    toUpdate.Estado = model.Estado;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<Auditoria, AuditoriaSnsDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
