<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListCategorias.aspx.cs" Inherits="ProyectoRaiz.Categories.Pages.ListCategorias" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h1>Lista de Categorías</h1>
        
        <div class="actions">
            <asp:HyperLink runat="server" NavigateUrl="~/Categories/Pages/NuevaCategoria.aspx" CssClass="btn btn-primary">Nueva Categoría</asp:HyperLink>
        </div>
        
        <div class="filter-section">
            <asp:Label runat="server" AssociatedControlID="txtBuscar">Buscar:</asp:Label>
            <asp:TextBox ID="txtBuscar" runat="server"></asp:TextBox>
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="btn btn-primary" />
            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" OnClick="btnLimpiar_Click" CssClass="btn btn-ghost" />
        </div>
        
        <div class="grid-section">
            <cc:CategoriaControl ID="categoriaControl" runat="server" />
        </div>
    </div>
</asp:Content>