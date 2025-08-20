using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoRaiz.Models;

namespace ProyectoRaiz.Controls
{
    [DefaultProperty("DataSource")]
    [ToolboxData("<{0}:CategoriaControl runat=\"server\"></{0}:CategoriaControl>")]
    public class CategoriaControl : CompositeControl
    {
        protected GridView listaCategorias;

        public IEnumerable<Categoria> DataSource { get; set; }
        public bool AllowPaging { get; set; } = true;
        public int PageSize { get; set; } = 10;

        public event EventHandler<CategoriaEventArgs> EditRequested;
        public event EventHandler<CategoriaEventArgs> DeleteRequested;

        protected override void CreateChildControls()
        {
            Controls.Clear();

            listaCategorias = new GridView
            {
                ID = "listaCategorias",
                AutoGenerateColumns = false,
                AllowPaging = AllowPaging,
                PageSize = PageSize,
                CssClass = "cat-table",
                DataKeyNames = new[] { "Id" }
            };

            listaCategorias.Columns.Add(new BoundField { DataField = "Id", HeaderText = "ID", ReadOnly = true });
            listaCategorias.Columns.Add(new BoundField { DataField = "Nombre", HeaderText = "Nombre" });
            listaCategorias.Columns.Add(new BoundField { DataField = "Descripcion", HeaderText = "Descripción" });

            var accionesColumn = new TemplateField { HeaderText = "Acciones" };
            accionesColumn.ItemTemplate = new AccionesTemplate(this);
            listaCategorias.Columns.Add(accionesColumn);

            listaCategorias.RowCommand += ListaCategorias_RowCommand;
            listaCategorias.PageIndexChanging += ListaCategorias_PageIndexChanging;

            Controls.Add(listaCategorias);
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            if (DataSource != null && listaCategorias != null)
            {
                listaCategorias.DataSource = DataSource;
                listaCategorias.DataBind();
            }
        }

        private void ListaCategorias_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandArgument == null) return;

            if (!int.TryParse(e.CommandArgument.ToString(), out int id)) return;

            if (e.CommandName == "EditCategory")
            {
                EditRequested?.Invoke(this, new CategoriaEventArgs(id));
            }
            else if (e.CommandName == "DeleteCategory")
            {
                DeleteRequested?.Invoke(this, new CategoriaEventArgs(id));
            }
        }

        private void ListaCategorias_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            listaCategorias.PageIndex = e.NewPageIndex;

            if (DataSource != null)
            {
                listaCategorias.DataSource = DataSource;
                listaCategorias.DataBind();
            }
        }

        private class AccionesTemplate : ITemplate
        {
            private readonly CategoriaControl _parentControl;

            public AccionesTemplate(CategoriaControl parentControl)
            {
                _parentControl = parentControl;
            }

            public void InstantiateIn(Control container)
            {
                var editar = new LinkButton
                {
                    CommandName = "EditCategory",
                    Text = "Editar",
                    CssClass = "action-link",
                    CausesValidation = false
                };

                var eliminar = new LinkButton
                {
                    CommandName = "DeleteCategory",
                    Text = "Eliminar",
                    CssClass = "action-link js-delete-confirm",
                    CausesValidation = false
                };

                container.Controls.Add(editar);
                container.Controls.Add(new LiteralControl(" "));
                container.Controls.Add(eliminar);

                editar.DataBinding += (s, e) =>
                {
                    var btn = (LinkButton)s;
                    var row = (GridViewRow)btn.NamingContainer;
                    btn.CommandArgument = _parentControl.listaCategorias.DataKeys[row.RowIndex].Value.ToString();
                };

                eliminar.DataBinding += (s, e) =>
                {
                    var btn = (LinkButton)s;
                    var row = (GridViewRow)btn.NamingContainer;
                    btn.CommandArgument = _parentControl.listaCategorias.DataKeys[row.RowIndex].Value.ToString();
                };
            }
        }
    }

    public class CategoriaEventArgs : EventArgs
    {
        public int Id { get; }

        public CategoriaEventArgs(int id)
        {
            Id = id;
        }
    }
}