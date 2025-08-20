using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoRaiz.Models;

namespace ProyectoRaiz.Controls
{
    [DefaultProperty("DataSource")]
    [ToolboxData("<{0}:PlantaControl runat=\"server\"></{0}:PlantaControl>")]
    public class PlantaControl : CompositeControl
    {
        protected GridView listaPlantas;

        public IEnumerable<Planta> DataSource { get; set; }
        public bool AllowPaging { get; set; } = true;
        public int PageSize { get; set; } = 10;

        public event EventHandler<PlantaEventArgs> EditRequested;
        public event EventHandler<PlantaEventArgs> DeleteRequested;
        public event EventHandler<PlantaEventArgs> ViewRequested;

        protected override void CreateChildControls()
        {
            Controls.Clear();

            listaPlantas = new GridView
            {
                ID = "listaPlantas",
                AutoGenerateColumns = false,
                AllowPaging = AllowPaging,
                PageSize = PageSize,
                CssClass = "cat-table",
                DataKeyNames = new[] { "Id" }
            };

            listaPlantas.Columns.Add(new BoundField { DataField = "Id", HeaderText = "ID", ReadOnly = true });
            listaPlantas.Columns.Add(new BoundField { DataField = "Nombre", HeaderText = "Nombre" });
            listaPlantas.Columns.Add(new BoundField { DataField = "NombreCientifico", HeaderText = "Nombre Científico" });
            listaPlantas.Columns.Add(new BoundField { DataField = "CategoriaNombre", HeaderText = "Categoría" });
            listaPlantas.Columns.Add(new BoundField { DataField = "Precio", HeaderText = "Precio", DataFormatString = "{0:c}" });
            listaPlantas.Columns.Add(new BoundField { DataField = "Stock", HeaderText = "Stock" });

            var accionesColumn = new TemplateField { HeaderText = "Acciones" };
            accionesColumn.ItemTemplate = new AccionesTemplate(this);
            listaPlantas.Columns.Add(accionesColumn);

            listaPlantas.RowCommand += ListaPlantas_RowCommand;
            listaPlantas.PageIndexChanging += ListaPlantas_PageIndexChanging;

            Controls.Add(listaPlantas);
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            if (DataSource != null && listaPlantas != null)
            {
                listaPlantas.DataSource = DataSource;
                listaPlantas.DataBind();
            }
        }

        private void ListaPlantas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandArgument == null) return;

            if (!int.TryParse(e.CommandArgument.ToString(), out int id)) return;

            if (e.CommandName == "EditPlant")
            {
                EditRequested?.Invoke(this, new PlantaEventArgs(id));
            }
            else if (e.CommandName == "DeletePlant")
            {
                DeleteRequested?.Invoke(this, new PlantaEventArgs(id));
            }
            else if (e.CommandName == "ViewPlant")
            {
                ViewRequested?.Invoke(this, new PlantaEventArgs(id));
            }
        }

        private void ListaPlantas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            listaPlantas.PageIndex = e.NewPageIndex;

            if (DataSource != null)
            {
                listaPlantas.DataSource = DataSource;
                listaPlantas.DataBind();
            }
        }

        private class AccionesTemplate : ITemplate
        {
            private readonly PlantaControl _parentControl;

            public AccionesTemplate(PlantaControl parentControl)
            {
                _parentControl = parentControl;
            }

            public void InstantiateIn(Control container)
            {
                var ver = new LinkButton
                {
                    CommandName = "ViewPlant",
                    Text = "Ver",
                    CssClass = "action-link",
                    CausesValidation = false
                };

                var editar = new LinkButton
                {
                    CommandName = "EditPlant",
                    Text = "Editar",
                    CssClass = "action-link",
                    CausesValidation = false
                };

                var eliminar = new LinkButton
                {
                    CommandName = "DeletePlant",
                    Text = "Eliminar",
                    CssClass = "action-link js-delete-confirm",
                    CausesValidation = false
                };

                container.Controls.Add(ver);
                container.Controls.Add(new LiteralControl(" "));
                container.Controls.Add(editar);
                container.Controls.Add(new LiteralControl(" "));
                container.Controls.Add(eliminar);

                ver.DataBinding += (s, e) =>
                {
                    var btn = (LinkButton)s;
                    var row = (GridViewRow)btn.NamingContainer;
                    btn.CommandArgument = _parentControl.listaPlantas.DataKeys[row.RowIndex].Value.ToString();
                };

                editar.DataBinding += (s, e) =>
                {
                    var btn = (LinkButton)s;
                    var row = (GridViewRow)btn.NamingContainer;
                    btn.CommandArgument = _parentControl.listaPlantas.DataKeys[row.RowIndex].Value.ToString();
                };

                eliminar.DataBinding += (s, e) =>
                {
                    var btn = (LinkButton)s;
                    var row = (GridViewRow)btn.NamingContainer;
                    btn.CommandArgument = _parentControl.listaPlantas.DataKeys[row.RowIndex].Value.ToString();
                };
            }
        }
    }

    public class PlantaEventArgs : EventArgs
    {
        public int Id { get; }

        public PlantaEventArgs(int id)
        {
            Id = id;
        }
    }
}