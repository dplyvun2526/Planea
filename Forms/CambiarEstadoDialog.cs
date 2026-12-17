using ProyectoDeskstop.Modelos;
using System;
using System.Windows.Forms;
using static ProyectoDeskstop.Idiomas;

namespace ProyectoDeskstop.Forms
{
    // Cambia el estado de una tarea.
    public partial class CambiarEstadoDialog : Form
    {
        // La BD solo tiene estos tres estados.
        private readonly string[] estados = { "Pendiente", "En progreso", "Finalizada" };

        public string Estado { get { return estados[cmbEstado.SelectedIndex]; } }

        public CambiarEstadoDialog(Tarea tarea)
        {
            InitializeComponent();
            Text = T("Cambiar estado");
            lblTarea.Text = tarea.Titulo;
            btnAceptar.Text = T("Guardar");
            btnCancelar.Text = T("Cancelar");

            foreach (string e in estados) cmbEstado.Items.Add(T(e));
            cmbEstado.SelectedIndex = Math.Max(0, Array.IndexOf(estados, tarea.Estado));
        }
    }
}
