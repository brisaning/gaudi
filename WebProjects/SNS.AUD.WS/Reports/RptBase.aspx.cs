using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SNS.AUD.BLL.Adapters;
using SNS.AUD.WS.Controllers;
using SNS.AUD.BLL.DataContracts;
using Newtonsoft.Json;

namespace SNS.AUD.WS.Reports
{
    public partial class RptBase : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    CustomReport.ShowToolBar = false;

                    var par = Request.QueryString;
                    var srpt = par["srpt"];

                    RptDC rpt = new RptDC();
                    rpt = JsonConvert.DeserializeObject<RptDC>(srpt);

                    rpt = ReportsAdd.Instance.GetRpt(rpt);

                    hfTitle.Value = rpt.TituloReporte;

                    GetRpt(rpt);
                }
                catch (Exception ex)
                {
                    var eq = ex;
                }
            }
        }

        protected void btnExportar_ServerClick(object sender, EventArgs e)
        {
            ExportRptToPDF();
        }

        public void GetRpt(RptDC rpt)
        {
            CustomReport.LocalReport.ReportPath = Server.MapPath($"~/Reports/RDLC/{rpt.Rdlc}.rdlc");
            CustomReport.LocalReport.DataSources.Clear();

            foreach (var dataset in rpt.Data)
            {
                ReportDataSource rdc = new ReportDataSource(dataset.Key, dataset.Value);
                CustomReport.LocalReport.DataSources.Add(rdc);
            }

            CustomReport.LocalReport.Refresh();
            CustomReport.DataBind();
        }

        public void ExportRptToPDF()
        {
            byte[] bytes = CustomReport.LocalReport.Render("PDF");

            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", $"attachment; filename=ReporteAuditoria_{DateTime.Today.ToString("yyyy_MM_dd")}.pdf");
            Response.BinaryWrite(bytes);
            Response.Flush();
            Response.End();
        }
    }
}