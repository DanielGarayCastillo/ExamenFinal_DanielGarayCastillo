using System;
using System.Web.UI;

namespace ProyectoRaiz.Categorias.Pages
{
    public partial class EliminarCategoria : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Cargar los datos de la categoría a eliminar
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
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            // Eliminar la categoría
            string id = lblId.Text;

            // Lógica para eliminar de la base de datos
            // Por ahora solo un mensaje
            System.Web.UI.ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Categoría eliminada: " + id + "');", true);

            // Redireccionar a la lista
            Response.Redirect("ListCategorias.aspx");
        }
    }
}