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
    public class CfgCierreAuditoriasAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(CfgCierreAuditoriasAd));
        protected static CfgCierreAuditoriasAd objControl = null;
        protected static IMapper Map = null;
        protected static IMapper VerMap = null;
        public CfgCierreAuditoriasAd()
        {
            MapperConfiguration CfgPeriodoConfig = new MapperConfiguration(cfg => cfg.CreateMap<Auditoria, AuditoriaCierreSnsDC>());
            Map = CfgPeriodoConfig.CreateMapper();
            MapperConfiguration VerAuditoriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<GetAuditoriaCierreSNS_Result, AuditoriaCierreSnsDC>());
            VerMap = VerAuditoriaConfig.CreateMapper();
        }

        public static CfgCierreAuditoriasAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new CfgCierreAuditoriasAd();
                return objControl;
            }
        }

        public List<AuditoriaCierreSnsDC> GetList()
        {
            try
            {
                List<GetAuditoriaCierreSNS_Result> result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetAuditoriaCierreSNS().ToList();
                }

                List<AuditoriaCierreSnsDC> model = new List<AuditoriaCierreSnsDC>();
                result.ForEach(p => model.Add(VerMap.Map<GetAuditoriaCierreSNS_Result, AuditoriaCierreSnsDC>(p)));
                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public AuditoriaCierreSnsDC GetById(Guid ID)
        {
            try
            {
                GetAuditoriaCierreSNS_Result result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = db.GetAuditoriaCierreSNS().FirstOrDefault(a => a.Id == ID);
                    //.GetAuditoriaSNS().Where(a=>a.Id==ID).FirstOrDefault();
                }

                AuditoriaCierreSnsDC model = new AuditoriaCierreSnsDC();            
                model = VerMap.Map<GetAuditoriaCierreSNS_Result, AuditoriaCierreSnsDC>(result);
                return model;

            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<AuditoriaCierreSnsDC> Update(AuditoriaCierreSnsDC Auditoria, string username)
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
                return Map.Map<Auditoria, AuditoriaCierreSnsDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<AuditoriaCierreSnsDC> UpdateState(AuditoriaCierreSnsDC model, string username)
        {
            try
            {
                AuditoriaDC aud = await AuditoriaAd.Instance.GetById(model.Id);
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
                return Map.Map<Auditoria, AuditoriaCierreSnsDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
