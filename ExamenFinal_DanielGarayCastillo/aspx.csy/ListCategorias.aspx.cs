using System;
using System.Collections.Generic;
using ProyectoRaiz.Services;
using ProyectoRaiz.Models;
using ProyectoRaiz.Controls;

namespace ProyectoRaiz.Categories.Pages
{
    public partial class ListCategorias : System.Web.UI.Page
    {
        private CategoriaService _categoriaService;

        protected void Page_Load(object sender, EventArgs e)
        {
            _categoriaService = new CategoriaService();

            if (!IsPostBack)
            {
                CargarCategorias();
            }

            categoriaControl.EditRequested += CategoriaControl_EditRequested;
            categoriaControl.DeleteRequested += CategoriaControl_DeleteRequested;
        }

        private void CargarCategorias()
        {
            var categorias = _categoriaService.GetAll();
            categoriaControl.DataSource = categorias;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string searchTerm = txtBuscar.Text.Trim();
            var categorias = _categoriaService.Search(searchTerm);
            categoriaControl.DataSource = categorias;
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            CargarCategorias();
        }

        private void CategoriaControl_EditRequested(object sender, CategoriaEventArgs e)
        {
            Response.Redirect($"~/Categories/Pages/EditarCategoria.aspx?id={e.Id}");
        }

        private void CategoriaControl_DeleteRequested(object sender, CategoriaEventArgs e)
        {
            try
            {
                _categoriaService.Delete(e.Id);
                ClientScript.RegisterStartupScript(this.GetType(), "success", "alert('Categoría eliminada correctamente');", true);
                CargarCategorias();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error", $"alert('Error al eliminar la categoría: {ex.Message}');", true);
            }
        }
    }
}