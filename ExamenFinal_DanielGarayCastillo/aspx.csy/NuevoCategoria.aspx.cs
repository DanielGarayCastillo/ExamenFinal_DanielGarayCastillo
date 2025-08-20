using System;
using ProyectoRaiz.Services;
using ProyectoRaiz.Models;

namespace ProyectoRaiz.Categories.Pages
{
    public partial class NuevaCategoria : System.Web.UI.Page
    {
        private CategoriaService _categoriaService;

        protected void Page_Load(object sender, EventArgs e)
        {
            _categoriaService = new CategoriaService();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    var categoria = new Categoria
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim()
                    };

                    int id = _categoriaService.Create(categoria);
                    Response.Redirect($"~/Categories/Pages/ListCategorias.aspx");
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "error", $"alert('Error al guardar la categoría: {ex.Message}');", true);
                }
            }
        }
    }
}