using System;
using System.Windows.Forms;
using static ProyectoDeskstop.Idiomas;

namespace ProyectoDeskstop.Forms
{
    // Pide los datos de un proyecto nuevo.
    public partial class NuevoProyectoDialog : Form
    {
        public string Nombre { get { return txtNombre.Text.Trim(); } }
        public string Descripcion { get { return txtDescripcion.Text.Trim(); } }
        public DateTime Inicio { get { return dtpInicio.Value.Date; } }
        public DateTime Entrega { get { return dtpEntrega.Value.Date; } }

        public NuevoProyectoDialog()
        {
            InitializeComponent();
            Text = T("Crear proyecto");
            lblNombre.Text = T("Nombre del proyecto");
            lblDescripcion.Text = T("Descripción");
            lblInicio.Text = T("Fecha de inicio");
            lblEntrega.Text = T("Fecha de entrega");
            btnAceptar.Text = T("Crear proyecto");
            btnCancelar.Text = T("Cancelar");
            dtpInicio.Value = DateTime.Today;
            dtpEntrega.Value = DateTime.Today.AddMonths(1);
        }
    }
}
