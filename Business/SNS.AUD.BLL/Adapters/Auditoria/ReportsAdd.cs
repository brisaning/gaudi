using AutoMapper;
using log4net;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.Adapters
{
    public class ReportsAdd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(ReportsAdd));
        protected static ReportsAdd objControl = null;
        protected static IMapper RptAuditoriaMap = null;

        public ReportsAdd()
        {
            MapperConfiguration RptAuditoriaConfig = new MapperConfiguration(cfg => cfg.CreateMap<RptAuditoria_Result, RptAuditoriaDC>());
            RptAuditoriaMap = RptAuditoriaConfig.CreateMapper();

        }

        public static ReportsAdd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new ReportsAdd();
                return objControl;
            }
        }

        public RptDC GetRpt(RptDC rpt)
        {

            switch (rpt.Rdlc)
            {
                case "RptAuditoria":
                    return GetRptAuditoria(rpt);
                default:
                    return null;
            }
        }

        private RptDC GetRptAuditoria(RptDC rpt)
        {
            try
            {
                var Id = rpt.Param["Id"].ToString();


                List<RptAuditoria_Result> res = null;
                using (AUDEntities db = new AUDEntities())
                {
                    res = db.RptAuditoria(Id).ToList();
                }

                List<RptAuditoriaDC> model = new List<RptAuditoriaDC>();
                res.ForEach(p => model.Add(RptAuditoriaMap.Map<RptAuditoria_Result, RptAuditoriaDC>(p)));

                rpt.Data.Add("DsAuditoria", model);

                return rpt;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
    }
}
