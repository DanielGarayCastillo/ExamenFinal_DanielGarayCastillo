using System;
using System.Collections.Generic;
using ProyectoRaiz.Services;
using ProyectoRaiz.Models;
using ProyectoRaiz.Controls;

namespace ProyectoRaiz.Plantas.Pages
{
    public partial class ListPlantas : System.Web.UI.Page
    {
        private PlantaService _plantaService;
        private CategoriaService _categoriaService;

        protected void Page_Load(object sender, EventArgs e)
        {
            _plantaService = new PlantaService();
            _categoriaService = new CategoriaService();

            if (!IsPostBack)
            {
                CargarCategorias();
                CargarPlantas();
            }

            plantaControl.EditRequested += PlantaControl_EditRequested;
            plantaControl.DeleteRequested += PlantaControl_DeleteRequested;
            plantaControl.ViewRequested += PlantaControl_ViewRequested;
        }

        private void CargarCategorias()
        {
            var categorias = _categoriaService.GetAll();
            ddlCategorias.DataSource = categorias;
            ddlCategorias.DataTextField = "Nombre";
            ddlCategorias.DataValueField = "Id";
            ddlCategorias.DataBind();
        }

        private void CargarPlantas()
        {
            List<Planta> plantas;

            if (ddlCategorias.SelectedValue != "0")
            {
                int categoriaId = Convert.ToInt32(ddlCategorias.SelectedValue);
                plantas = _plantaService.GetByCategoria(categoriaId);
            }
            else
            {
                plantas = _plantaService.GetAll();
            }

            plantaControl.DataSource = plantas;
        }

        protected void ddlCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarPlantas();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string searchTerm = txtBuscar.Text.Trim();
            var plantas = _plantaService.Search(searchTerm);
            plantaControl.DataSource = plantas;
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            ddlCategorias.SelectedValue = "0";
            CargarPlantas();
        }

        private void PlantaControl_EditRequested(object sender, PlantaEventArgs e)
        {
            Response.Redirect($"~/Plantas/Pages/EditarPlanta.aspx?id={e.Id}");
        }

        private void PlantaControl_DeleteRequested(object sender, PlantaEventArgs e)
        {
            try
            {
                _plantaService.Delete(e.Id);
                ClientScript.RegisterStartupScript(this.GetType(), "success", "alert('Planta eliminada correctamente');", true);
                CargarPlantas();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error", $"alert('Error al eliminar la planta: {ex.Message}');", true);
            }
        }

        private void PlantaControl_ViewRequested(object sender, PlantaEventArgs e)
        {
            Response.Redirect($"~/Plantas/Pages/DetallePlanta.aspx?id={e.Id}");
        }
    }
}