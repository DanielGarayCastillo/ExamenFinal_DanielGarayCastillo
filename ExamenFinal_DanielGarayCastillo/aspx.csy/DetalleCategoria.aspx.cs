using System;
using System.Web.UI;

namespace ProyectoRaiz.Categorias.Pages
{
    public partial class DetalleCategoria : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Cargar los datos de la categoría
                CargarCategoria();
            }
        }

        private void CargarCategoria()
        {
            // Obtener el ID de la URL
            string id = Request.QueryString["id"];

            if (!string.IsNullOrEmpty(id))
            {
                lblId.Text = id;
                // Aquí cargaríamos los datos de la categoría desde la BD
                // Por ahora solo valores de ejemplo
                lblNombre.Text = "Categoría de ejemplo";
                lblDescripcion.Text = "Descripción de ejemplo";
            }
        }
    }
}