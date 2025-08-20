<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListPlantas.aspx.cs" Inherits="ProyectoRaiz.Plantas.Pages.ListPlantas" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h1>Lista de Plantas</h1>
        
        <div class="actions">
            <asp:HyperLink runat="server" NavigateUrl="~/Plantas/Pages/NuevaPlanta.aspx" CssClass="btn btn-primary">Nueva Planta</asp:HyperLink>
        </div>
        
        <div class="filter-section">
            <asp:Label runat="server" AssociatedControlID="ddlCategorias">Filtrar por categoría:</asp:Label>
            <asp:DropDownList ID="ddlCategorias" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCategorias_SelectedIndexChanged">
                <asp:ListItem Value="0" Text="Todas las categorías"></asp:ListItem>
            </asp:DropDownList>
            
            <asp:Label runat="server" AssociatedControlID="txtBuscar">Buscar:</asp:Label>
            <asp:TextBox ID="txtBuscar" runat="server"></asp:TextBox>
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="btn btn-primary" />
            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" OnClick="btnLimpiar_Click" CssClass="btn btn-ghost" />
        </div>
        
        <div class="grid-section">
            <cc:PlantaControl ID="plantaControl" runat="server" />
        </div>
    </div>
</asp:Content>