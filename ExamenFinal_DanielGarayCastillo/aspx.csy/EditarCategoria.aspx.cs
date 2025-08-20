using System;
using System.Web.UI;

namespace ProyectoRaiz.Categorias.Pages
{
    public partial class EditarCategoria : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Cargar los datos de la categoría a editar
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
                txtNombre.Text = "Categoría de ejemplo";
                txtDescripcion.Text = "Descripción de ejemplo";
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // Actualizar la categoría
            string id = lblId.Text;
            string nombre = txtNombre.Text;
            string descripcion = txtDescripcion.Text;

            // Lógica para actualizar en la base de datos
            // Por ahora solo un mensaje
            System.Web.UI.ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Categoría actualizada: " + nombre + "');", true);
        }
    }
}