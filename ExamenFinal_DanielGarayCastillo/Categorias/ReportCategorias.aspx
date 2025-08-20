<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportCategorias.aspx.cs" Inherits="ProyectoRaiz.Categorias.Pages.ReportCategorias" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Reporte de Categorías</title>
    <link href="~/Categorias/Assets/css/categorias.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="cat-container">
            <div class="cat-card">
                <h2>Reporte de Categorías</h2>
                <div class="form-row">
                    <asp:Button ID="btnGenerarReporte" runat="server" Text="Generar Reporte" CssClass="btn btn-primary" OnClick="btnGenerarReporte_Click" />
                </div>
                <div class="form-row">
                    <asp:GridView ID="gvReporte" runat="server" AutoGenerateColumns="false" CssClass="cat-table">
                        <Columns>
                            <asp:BoundField DataField="Nombre" HeaderText="Categoría" />
                            <asp:BoundField DataField="Total" HeaderText="Total de Registros" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
    <script src="<%= ResolveUrl("~/Categorias/Assets/js/categorias.js") %>"></script>
</body>
</html>