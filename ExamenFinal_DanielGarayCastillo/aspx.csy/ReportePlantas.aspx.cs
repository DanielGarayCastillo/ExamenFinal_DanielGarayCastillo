using ProyectoRaiz.Controls;
using ProyectoRaiz.Data;
using System;
using System.Data;

namespace ProyectoRaiz.Plantas.Pages
{
    public partial class ReportePlantas : System.Web.UI.Page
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
            var dt = DbHelper.ExecuteDataTable("sp_ReportePlantasPorCategoria", CommandType.StoredProcedure);
            reporteControl.DataSource = dt;
        }
    }
}