<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EliminarCategoria.aspx.cs" Inherits="ProyectoRaiz.Categorias.Pages.EliminarCategoria" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Eliminar Categoría</title>
    <link href="~/Categorias/Assets/css/categorias.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="cat-container">
            <div class="cat-card">
                <h2>Eliminar Categoría</h2>
                <div class="form-row">
                    <label>¿Está seguro que desea eliminar la siguiente categoría?</label>
                </div>
                <div class="form-row">
                    <label>ID:</label>
                    <asp:Label ID="lblId" runat="server" CssClass="form-control"></asp:Label>
                </div>
                <div class="form-row">
                    <label>Nombre:</label>
                    <asp:Label ID="lblNombre" runat="server" CssClass="form-control"></asp:Label>
                </div>
                <div class="form-row">
                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-primary" OnClick="btnEliminar_Click" />
                    <asp:HyperLink runat="server" NavigateUrl="ListCategorias.aspx" CssClass="btn btn-ghost">Cancelar</asp:HyperLink>
                </div>
            </div>
        </div>
    </form>
    <script src="<%= ResolveUrl("~/Categorias/Assets/js/categorias.js") %>"></script>
</body>
</html>