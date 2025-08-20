using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoRaiz.Controls
{
    [DefaultProperty("DataSource")]
    [ToolboxData("<{0}:ReporteControl runat=\"server\"></{0}:ReporteControl>")]
    public class ReporteControl : CompositeControl
    {
        protected GridView reporteGrid;

        public IEnumerable<object> DataSource { get; set; }

        protected override void CreateChildControls()
        {
            Controls.Clear();

            reporteGrid = new GridView
            {
                ID = "reporteGrid",
                AutoGenerateColumns = false,
                CssClass = "cat-table"
            };

            reporteGrid.Columns.Add(new BoundField { DataField = "NombreCategoria", HeaderText = "Categoría" });
            reporteGrid.Columns.Add(new BoundField { DataField = "CantidadPlantas", HeaderText = "Cantidad de Plantas" });

            Controls.Add(reporteGrid);
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            if (DataSource != null && reporteGrid != null)
            {
                reporteGrid.DataSource = DataSource;
                reporteGrid.DataBind();
            }
        }
    }
}