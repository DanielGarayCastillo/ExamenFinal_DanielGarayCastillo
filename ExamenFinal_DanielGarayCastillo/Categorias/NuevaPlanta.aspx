<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NuevaPlanta.aspx.cs" Inherits="ProyectoRaiz.Plantas.Pages.NuevaPlanta" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h1>Nueva Planta</h1>
        
        <div class="form-section">
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtNombre">Nombre:</asp:Label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre" ErrorMessage="El nombre es requerido" Display="Dynamic" CssClass="error-message"></asp:RequiredFieldValidator>
            </div>
            
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtNombreCientifico">Nombre Científico:</asp:Label>
                <asp:TextBox ID="txtNombreCientifico" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtDescripcion">Descripción:</asp:Label>
                <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="ddlCategorias">Categoría:</asp:Label>
                <asp:DropDownList ID="ddlCategorias" runat="server" CssClass="form-control"></asp:DropDownList>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCategorias" ErrorMessage="Debe seleccionar una categoría" Display="Dynamic" CssClass="error-message"></asp:RequiredFieldValidator>
            </div>
            
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtPrecio">Precio:</asp:Label>
                <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPrecio" ErrorMessage="El precio es requerido" Display="Dynamic" CssClass="error-message"></asp:RequiredFieldValidator>
                <asp:CompareValidator runat="server" ControlToValidate="txtPrecio" Operator="GreaterThanEqual" ValueToCompare="0" Type="Currency" ErrorMessage="El precio debe ser un número positivo" Display="Dynamic" CssClass="error-message"></asp:CompareValidator>
            </div>
            
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="txtStock">Stock:</asp:Label>
                <asp:TextBox ID="txtStock" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtStock" ErrorMessage="El stock es requerido" Display="Dynamic" CssClass="error-message"></asp:RequiredFieldValidator>
                <asp:CompareValidator runat="server" ControlToValidate="txtStock" Operator="GreaterThanEqual" ValueToCompare="0" Type="Integer" ErrorMessage="El stock debe ser un número positivo" Display="Dynamic" CssClass="error-message"></asp:CompareValidator>
            </div>
            
            <div class="form-group">
                <asp:Label runat="server" AssociatedControlID="fuImagen">Imagen:</asp:Label>
                <asp:FileUpload ID="fuImagen" runat="server" CssClass="form-control" />
            </div>
            
            <div class="form-actions">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="btn btn-primary" />
                <asp:HyperLink runat="server" NavigateUrl="~/Plantas/Pages/ListPlantas.aspx" CssClass="btn btn-ghost">Cancelar</asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>