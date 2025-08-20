using System;
using System.Data;
using System.Web.UI;

namespace ProyectoRaiz.Categorias.Pages
{
    public partial class ReportCategorias : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // No cargamos datos hasta que se presione el botón
            }
        }

        protected void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            // Generar el reporte
            // Por ahora creamos datos de ejemplo
            DataTable dt = new DataTable();
            dt.Columns.Add("Nombre", typeof(string));
            dt.Columns.Add("Total", typeof(int));

            dt.Rows.Add("Categoría 1", 15);
            dt.Rows.Add("Categoría 2", 8);
            dt.Rows.Add("Categoría 3", 23);

            gvReporte.DataSource = dt;
            gvReporte.DataBind();
        }
    }
}