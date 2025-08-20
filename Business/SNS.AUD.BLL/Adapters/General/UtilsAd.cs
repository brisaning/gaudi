using log4net;
using SNS.AUD.DAL.Model;
using SNS.Utils;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.Adapters
{
    public class UtilsAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(UtilsAd));
        protected static UtilsAd objControl = null;
        protected static List<DateTime> Festivos = null;
        public UtilsAd()
        {
        }
        public static UtilsAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new UtilsAd();
                return objControl;
            }
        }
        public async Task<CMToken> RunParser(string formula, Dictionary<string, CMToken> param)
        {
            CMParser parser = new CMParser();
            if (CMFestivos.Fechas == null || 0 == CMFestivos.Fechas.Count)
                CMFestivos.Fechas = await Instance.GetFestivos();
            do formula = formula.Replace("\r", " ").Replace("\n", " ");
            while (formula.Replace("\r", " ").Replace("\n", " ") != formula);
            parser.NewScript(formula, param);
            if (parser.RunScript())
            {
                return parser.ResultToken();
            }
            else
            {
                throw new InvalidOperationException(parser.ResultToken().text);
            }
        }

        public async Task<List<DateTime>> GetFestivos()
        {
            if (Festivos != null)
                return Festivos;

            List<Festivos> result = null;
            using (AUDEntities db = new AUDEntities())
            {
                result = await db.Festivos.ToListAsync();
            }
            Festivos = new List<DateTime>();
            result.ForEach(p => Festivos.Add(p.Fecha));
            return Festivos;
        }
    }
}
