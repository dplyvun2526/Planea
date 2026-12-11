using System.Windows.Forms;
using static ProyectoDeskstop.Idiomas;

namespace ProyectoDeskstop.Forms
{
    // Pide los datos de una cuenta nueva.
    public partial class CrearCuentaDialog : Form
    {
        public string Nombre { get { return txtNombre.Text.Trim(); } }
        public string Apellidos { get { return txtApellidos.Text.Trim(); } }
        public string Correo { get { return txtCorreo.Text.Trim(); } }
        public string Clave { get { return txtClave.Text; } }
        public string ClaveRepetida { get { return txtClave2.Text; } }

        public CrearCuentaDialog()
        {
            InitializeComponent();
            Text = T("Crear cuenta");
            lblNombre.Text = T("Nombre");
            lblApellidos.Text = T("Apellidos");
            lblCorreo.Text = T("Correo electrónico");
            lblClave.Text = T("Contraseña");
            lblClave2.Text = T("Repite la contraseña");
            btnAceptar.Text = T("Crear cuenta");
            btnCancelar.Text = T("Cancelar");
        }
    }
}
