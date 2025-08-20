namespace SNS.AUD.BLL.Adapters
{/*
    public class DynamicGridAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(DynamicGridAd));
        protected static DynamicGridAd objControl = null;
        public static DynamicGridAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new DynamicGridAd();
                return objControl;
            }
        }
        public async Task<DynamicGridDC> GetPlantillaDynamicGrid(Guid id)
        {
            DynamicGridDC model = new DynamicGridDC()
            {
                Id = id
            };

            model.Columns = await GetPlantillaColumns(id);
            model.Rows = await GetPlantillaRows(model);
            return model;
        }
        public async Task<CfgPlantillaDC> GetPlantillaEmpty(Guid id)
        {
            try
            {
                CfgPlantillaDC cfgPlantilla = new CfgPlantillaDC()
                {
                    IdCfgConjuntoDatos = id
                };
                cfgPlantilla.Columnas = await GetPlantillaColumns(id);
                return cfgPlantilla;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw ex;
            }
        }
        public async Task<CfgPlantillaDC> GetPlantillaById(Guid id)
        {
            try
            {
                CfgPlantillaDC cfgPlantilla = await CfgPlantillaAd.Instance.GetById(id);
                cfgPlantilla.Columnas = await GetPlantillaColumns(cfgPlantilla.IdCfgConjuntoDatos);

                XmlDocument xmldoc = new XmlDocument();
                xmldoc.LoadXml(cfgPlantilla.RegistroXML);
                foreach (GridColumnDC col in cfgPlantilla.Columnas)
                {
                    XmlNode node = xmldoc.SelectSingleNode("/Registro/Col" + col.Id);
                    if (node != null)
                    {
                        col.Valor = node.InnerText;
                        if (node.Attributes["ReadOnly"] != null && bool.TryParse(node.Attributes["ReadOnly"].Value, out bool ReadOnly))
                            col.ReadOnly = ReadOnly;
                    }
                }
                return cfgPlantilla;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw ex;
            }
        }
        private async Task<List<GridColumnDC>> GetPlantillaColumns(Guid id)
        {
            try
            {
                List<GridColumnDC> retValue = new List<GridColumnDC>();
                List<CfgColumnaDC> Columns = await CfgColumnaAd.Instance.GetList(id);
                foreach (CfgColumnaDC c in Columns.Where(p => p.Activo == true))
                {
                    GridColumnDC gc = new GridColumnDC()
                    {
                        Id = c.Orden,
                        Nombre = c.Nombre,
                        ETipoDato = c.ETipoDato,
                        Ayuda = c.Ayuda,
                        ReadOnly = false,
                        Valores = new List<string>()
                    };

                    if (gc.ETipoDato == Enums.ETipoDato.Lista)
                    {
                        List<CfgValorTipoDC> Valores = await CfgValorTipoAd.Instance.GetList(c.IdCfgTipoDato);
                        Valores.ForEach(p => gc.Valores.Add(p.Valor));
                        gc.Valor = gc.Valores.FirstOrDefault();
                    }
                    retValue.Add(gc);
                }
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw ex;
            }
        }
        private async Task<List<GridRowDC>> GetPlantillaRows(DynamicGridDC model)
        {

            try
            {
                List<GridRowDC> retValue = new List<GridRowDC>();
                List<CfgPlantillaDC> cfgPlantillaDC = await CfgPlantillaAd.Instance.GetList(model.Id);
                foreach (CfgPlantillaDC p in cfgPlantillaDC.OrderBy(p => p.Orden))
                {
                    GridRowDC gr = new GridRowDC();
                    gr.Id = p.Id;
                    gr.Orden = p.Orden;
                    gr.Activo = p.Activo;
                    gr.Data = new Dictionary<int, string>();
                    XmlDocument xmldoc = new XmlDocument();
                    xmldoc.LoadXml(p.RegistroXML);

                    foreach (GridColumnDC col in model.Columns)
                    {
                        XmlNode node = xmldoc.SelectSingleNode("/Registro/Col" + col.Id);
                        gr.Data.Add(col.Id, node.InnerText);
                    }
                    retValue.Add(gr);
                }
                return retValue;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw ex;
            }
        }
    }*/
}
