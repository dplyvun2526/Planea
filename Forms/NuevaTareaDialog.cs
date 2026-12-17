using ProyectoDeskstop.Servicios;
using ProyectoDeskstop.Modelos;
using ProyectoDeskstop.API;
using System;
using System.Windows.Forms;
using static ProyectoDeskstop.Idiomas;

namespace ProyectoDeskstop.Forms
{
    // Pide los datos de una tarea nueva.
    public partial class NuevaTareaDialog : Form
    {
        public string Titulo { get { return txtTitulo.Text.Trim(); } }
        public int IdProyecto { get { return Datos.Proyectos[cmbProyecto.SelectedIndex].Id; } }
        public string Prioridad { get { return new[] { "Alta", "Media", "Baja" }[cmbPrioridad.SelectedIndex]; } }
        public int IdResponsable { get { return cmbResponsable.SelectedIndex < 0 ? 0 : Servicio.Usuarios[cmbResponsable.SelectedIndex].IdUser; } }
        public DateTime Limite { get { return dtpLimite.Value.Date; } }

        public NuevaTareaDialog()
        {
            InitializeComponent();
            Text = T("Crear tarea");
            lblTitulo.Text = T("Título de la tarea:");
            lblProyecto.Text = T("Proyecto");
            lblPrioridad.Text = T("Prioridad");
            lblResponsable.Text = T("Responsable");
            lblLimite.Text = T("Fecha límite");
            btnAceptar.Text = T("Crear tarea");
            btnCancelar.Text = T("Cancelar");

            foreach (Proyecto p in Datos.Proyectos) cmbProyecto.Items.Add(p.Nombre);
            if (cmbProyecto.Items.Count > 0) cmbProyecto.SelectedIndex = 0;

            cmbPrioridad.Items.AddRange(new object[] { T("Alta"), T("Media"), T("Baja") });
            cmbPrioridad.SelectedIndex = 1;

            foreach (ApiUsuario u in Servicio.Usuarios) cmbResponsable.Items.Add(u.NameUser + " " + u.LastnameUser);
            cmbResponsable.SelectedIndex = Servicio.Usuarios.FindIndex(u => u.IdUser == Servicio.IdUsuario);

            dtpLimite.Value = DateTime.Today.AddDays(7);
        }
    }
}
