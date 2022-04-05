<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RptBase.aspx.cs" Inherits="SNS.AUD.WS.Reports.RptBase" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="FormRptBase" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <rsweb:ReportViewer ID="CustomReport" runat="server" Width="100%"></rsweb:ReportViewer>
        </div>
    </form>
</body>
</html>
