<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditarCategoria.aspx.cs" Inherits="ProyectoRaiz.Categorias.Pages.EditarCategoria" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Editar Categoría</title>
    <link href="~/Categorias/Assets/css/categorias.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="cat-container">
            <div class="cat-card">
                <h2>Editar Categoría</h2>
                <div class="form-row">
                    <label>ID:</label>
                    <asp:Label ID="lblId" runat="server" CssClass="form-control"></asp:Label>
                </div>
                <div class="form-row">
                    <label>Nombre:</label>
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-row">
                    <label>Descripción:</label>
                    <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-row">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                    <asp:HyperLink runat="server" NavigateUrl="ListCategorias.aspx" CssClass="btn btn-ghost">Cancelar</asp:HyperLink>
                </div>
            </div>
        </div>
    </form>
    <script src="<%= ResolveUrl("~/Categorias/Assets/js/categorias.js") %>"></script>
</body>
</html>