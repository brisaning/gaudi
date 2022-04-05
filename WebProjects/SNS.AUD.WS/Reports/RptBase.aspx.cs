using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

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
                    var par = Request.QueryString;

                    CustomReport.LocalReport.ReportPath = Server.MapPath("~/Reports/RDLC/RptAuditoria.rdlc");
                    CustomReport.LocalReport.SetParameters(new ReportParameter("IdAuditoria", "C18C34EF-A17E-4F9D-9FB7-5A8E61398A86"));
                    CustomReport.LocalReport.Refresh();
                    CustomReport.DataBind();
                }
                catch (Exception ex)
                {
                    var eq = ex;
                }

            }
        }
    }
}


//List<Customer> customers = null;
//using (var _context = new EmployeeManagementEntities())
//{
//    customers = _context.Customers.Where(t => t.FirstName.Contains(searchText) || t.LastName.Contains(searchText)).OrderBy(a => a.CustomerID).ToList();
//    CustomerListReportViewer.LocalReport.ReportPath = Server.MapPath("~/Reports/RDLC/Report1.rdlc");
//    CustomerListReportViewer.LocalReport.DataSources.Clear();
//    ReportDataSource rdc = new ReportDataSource("CustomerDataSet", customers);
//    CustomerListReportViewer.LocalReport.DataSources.Add(rdc);
//    CustomerListReportViewer.LocalReport.Refresh();
//    CustomerListReportViewer.DataBind();
//}