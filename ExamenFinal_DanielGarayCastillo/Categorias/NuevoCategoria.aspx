<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NuevaCategoria.aspx.cs" Inherits="ProyectoRaiz.Categories.Pages.NuevaCategoria" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h1>Nueva Categoría</h1>
        
        <div class="form-section">
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtNombre">Nombre:</asp:Label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre" ErrorMessage="El nombre es requerido" Display="Dynamic" CssClass="error-message"></asp:RequiredFieldValidator>
            </div>
            
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtDescripcion">Descripción:</asp:Label>
                <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control"></asp:TextBox>
            </div>
            
            <div class="form-actions">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="btn btn-primary" />
                <asp:HyperLink runat="server" NavigateUrl="~/Categories/Pages/ListCategorias.aspx" CssClass="btn btn-ghost">Cancelar</asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>