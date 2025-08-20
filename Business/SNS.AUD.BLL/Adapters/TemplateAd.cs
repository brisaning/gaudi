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
    public class TemplateAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(TemplateAd));
        protected static TemplateAd objControl = null;
        protected static IMapper Map = null;
        public TemplateAd()
        {
            MapperConfiguration TemplateConfig = new MapperConfiguration(cfg => cfg.CreateMap<Template, TemplateDC>());
            Map = TemplateConfig.CreateMapper();
        }
        public static TemplateAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new TemplateAd();
                return objControl;
            }
        }
        public async Task<List<TemplateDC>> GetList()
        {
            try
            {
                List<Template> result = new List<Template>();
                using (AUDEntities db = new AUDEntities())
                {
                }

                List<TemplateDC> retValue = new List<TemplateDC>();
                result.ForEach(p => retValue.Add(Map.Map<Template, TemplateDC>(p)));
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<TemplateDC> GetById(Guid id)
        {
            try
            {
                Template result = null;
                using (AUDEntities db = new AUDEntities())
                {
                }
                return Map.Map<Template, TemplateDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<TemplateDC> Add(TemplateDC Template, string username)
        {
            try
            {
                Template toAdd = new Template()
                {
                    Id = Template.Id = Guid.NewGuid(),
                    Activo = true,
                    UsuarioReg = username,
                    FechaReg = DateTime.Now,
                    UsuarioMod = username,
                    FechaMod = DateTime.Now
                };

                using (AUDEntities db = new AUDEntities())
                {
                    await db.SaveChangesAsync(username);
                }

                return Map.Map<Template, TemplateDC>(toAdd);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<TemplateDC> Update(TemplateDC Template, string username)
        {
            try
            {
                Template toUpdate = null;
                using (AUDEntities db = new AUDEntities())
                {
                    //toUpdate = await db.Template.FindAsync(Template.Id);

                    if (toUpdate == null)
                        throw new InvalidOperationException();

                    toUpdate.Activo = Template.Activo;
                    toUpdate.UsuarioMod = username;
                    toUpdate.FechaMod = DateTime.Now;
                    await db.SaveChangesAsync(username);
                }
                return Map.Map<Template, TemplateDC>(toUpdate);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
