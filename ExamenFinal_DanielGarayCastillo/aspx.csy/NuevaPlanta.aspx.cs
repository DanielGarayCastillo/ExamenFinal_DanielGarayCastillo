using System;
using ProyectoRaiz.Services;
using ProyectoRaiz.Models;

namespace ProyectoRaiz.Plantas.Pages
{
    public partial class NuevaPlanta : System.Web.UI.Page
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
            }
        }

        private void CargarCategorias()
        {
            var categorias = _categoriaService.GetAll();
            ddlCategorias.DataSource = categorias;
            ddlCategorias.DataTextField = "Nombre";
            ddlCategorias.DataValueField = "Id";
            ddlCategorias.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    var planta = new Planta
                    {
                        Nombre = txtNombre.Text.Trim(),
                        NombreCientifico = txtNombreCientifico.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        CategoriaId = Convert.ToInt32(ddlCategorias.SelectedValue),
                        Precio = Convert.ToDecimal(txtPrecio.Text),
                        Stock = Convert.ToInt32(txtStock.Text)
                    };

                    if (fuImagen.HasFile)
                    {
                        planta.Imagen = fuImagen.FileName;
                    }

                    int id = _plantaService.Create(planta);
                    Response.Redirect($"~/Plantas/Pages/DetallePlanta.aspx?id={id}");
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "error", $"alert('Error al guardar la planta: {ex.Message}');", true);
                }
            }
        }
    }
}