<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportePlantas.aspx.cs" Inherits="ProyectoRaiz.Plantas.Pages.ReportePlantas" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h1>Reporte de Plantas por Categoría</h1>
        
        <div class="actions">
            <asp:Button ID="btnGenerarReporte" runat="server" Text="Generar Reporte" OnClick="btnGenerarReporte_Click" CssClass="btn btn-primary" />
        </div>
        
        <div class="report-section">
            <cc:ReporteControl ID="reporteControl" runat="server" />
        </div>
    </div>
</asp:Content>