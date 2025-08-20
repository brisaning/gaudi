<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RptBase.aspx.cs" Inherits="SNS.AUD.WS.Reports.RptBase" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css">
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.6.0/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.0/js/bootstrap.min.js"></script>
</head>
<body>
    <form id="FormRptBase" runat="server">
        <asp:HiddenField ID="hfTitle" runat="server"></asp:HiddenField>
        <div id="content">
            <div class="col-md-12">
                <div class="btn-group pull-right" role="group">
                    <button id="btn" type="button" class="btn btn-xs btn btn-xs btn-primary" data-toggle="tooltip" data-placement="left" title="Exportar" runat="server" onserverclick="btnExportar_ServerClick">
                        <span class="glyphicon glyphicon-export"></span>Exportar
                    </button>
                </div>
            </div>
            <div id="Rpt" class="col-md-12">
                <hr />
                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <rsweb:ReportViewer ID="CustomReport" runat="server" SizeToReportContent="true"></rsweb:ReportViewer>
            </div>
        </div>
        <style>
            #CustomReport {
                display: flex;
                justify-content: center;
            }

            .btn-group > .btn:first-child {
                margin-left: 0;
            }

            .btn-primary {
                color: #fff;
                background-color: #198820;
                border-color: #284d29;
            }

            .btn {
                display: inline-block;
                padding: 3px 6px;
                margin-bottom: 0;
                font-size: 14px;
                font-weight: 300;
                line-height: 1.42857143;
                text-align: center;
                white-space: nowrap;
                vertical-align: middle;
                -ms-touch-action: manipulation;
                touch-action: manipulation;
                cursor: pointer;
                -webkit-user-select: none;
                -moz-user-select: none;
                -ms-user-select: none;
                user-select: none;
                background-image: none;
                border: 1px solid transparent;
                border-radius: 4px;
            }

            button, select {
                text-transform: none;
            }

            button {
                overflow: visible;
            }
        </style>
    </form>
</body>
</html>



