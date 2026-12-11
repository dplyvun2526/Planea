namespace ProyectoDeskstop
{
    partial class FormInicioSesion
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTarjeta;
        private System.Windows.Forms.Label lblLogoLogin;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblSubtituloLogin;
        private System.Windows.Forms.Label lblEntrarComo;
        private System.Windows.Forms.Button btnRolUsuario;
        private System.Windows.Forms.Button btnRolAdministrador;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnIniciarSesion;
        private System.Windows.Forms.Label lblSinCuenta;
        private System.Windows.Forms.Button btnCrearCuenta;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.panelTarjeta = new System.Windows.Forms.Panel();
            this.lblLogoLogin = new System.Windows.Forms.Label();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblSubtituloLogin = new System.Windows.Forms.Label();
            this.lblEntrarComo = new System.Windows.Forms.Label();
            this.btnRolUsuario = new System.Windows.Forms.Button();
            this.btnRolAdministrador = new System.Windows.Forms.Button();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnIniciarSesion = new System.Windows.Forms.Button();
            this.lblSinCuenta = new System.Windows.Forms.Label();
            this.btnCrearCuenta = new System.Windows.Forms.Button();
            this.panelTarjeta.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTarjeta
            // 
            this.panelTarjeta.BackColor = System.Drawing.Color.White;
            this.panelTarjeta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTarjeta.Controls.Add(this.lblLogoLogin);
            this.panelTarjeta.Controls.Add(this.lblBienvenida);
            this.panelTarjeta.Controls.Add(this.lblSubtituloLogin);
            this.panelTarjeta.Controls.Add(this.lblEntrarComo);
            this.panelTarjeta.Controls.Add(this.btnRolUsuario);
            this.panelTarjeta.Controls.Add(this.btnRolAdministrador);
            this.panelTarjeta.Controls.Add(this.lblEmail);
            this.panelTarjeta.Controls.Add(this.txtEmail);
            this.panelTarjeta.Controls.Add(this.lblPassword);
            this.panelTarjeta.Controls.Add(this.txtPassword);
            this.panelTarjeta.Controls.Add(this.btnIniciarSesion);
            this.panelTarjeta.Controls.Add(this.lblSinCuenta);
            this.panelTarjeta.Controls.Add(this.btnCrearCuenta);
            this.panelTarjeta.Location = new System.Drawing.Point(40, 30);
            this.panelTarjeta.Name = "panelTarjeta";
            this.panelTarjeta.Size = new System.Drawing.Size(340, 470);
            // 
            // lblLogoLogin
            // 
            this.lblLogoLogin.BackColor = System.Drawing.Color.FromArgb(15, 39, 71);
            this.lblLogoLogin.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblLogoLogin.ForeColor = System.Drawing.Color.White;
            this.lblLogoLogin.Location = new System.Drawing.Point(144, 26);
            this.lblLogoLogin.Name = "lblLogoLogin";
            this.lblLogoLogin.Size = new System.Drawing.Size(52, 52);
            this.lblLogoLogin.Text = "P";
            this.lblLogoLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblBienvenida.Location = new System.Drawing.Point(0, 92);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(340, 28);
            this.lblBienvenida.Text = "Bienvenido a Planea";
            this.lblBienvenida.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtituloLogin
            // 
            this.lblSubtituloLogin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtituloLogin.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtituloLogin.Location = new System.Drawing.Point(0, 122);
            this.lblSubtituloLogin.Name = "lblSubtituloLogin";
            this.lblSubtituloLogin.Size = new System.Drawing.Size(340, 20);
            this.lblSubtituloLogin.Text = "Inicia sesión para continuar";
            this.lblSubtituloLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEntrarComo
            // 
            this.lblEntrarComo.AutoSize = true;
            this.lblEntrarComo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEntrarComo.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblEntrarComo.Location = new System.Drawing.Point(30, 165);
            this.lblEntrarComo.Name = "lblEntrarComo";
            this.lblEntrarComo.Text = "Entrar como";
            // 
            // btnRolUsuario
            // 
            this.btnRolUsuario.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRolUsuario.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnRolUsuario.FlatAppearance.BorderSize = 0;
            this.btnRolUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRolUsuario.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnRolUsuario.ForeColor = System.Drawing.Color.White;
            this.btnRolUsuario.Location = new System.Drawing.Point(30, 188);
            this.btnRolUsuario.Name = "btnRolUsuario";
            this.btnRolUsuario.Size = new System.Drawing.Size(145, 34);
            this.btnRolUsuario.Text = "Usuario";
            this.btnRolUsuario.UseVisualStyleBackColor = false;
            this.btnRolUsuario.Click += new System.EventHandler(this.btnRolUsuario_Click);
            // 
            // btnRolAdministrador
            // 
            this.btnRolAdministrador.BackColor = System.Drawing.Color.White;
            this.btnRolAdministrador.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnRolAdministrador.FlatAppearance.BorderSize = 1;
            this.btnRolAdministrador.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRolAdministrador.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnRolAdministrador.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.btnRolAdministrador.Location = new System.Drawing.Point(165, 188);
            this.btnRolAdministrador.Name = "btnRolAdministrador";
            this.btnRolAdministrador.Size = new System.Drawing.Size(145, 34);
            this.btnRolAdministrador.Text = "Administrador";
            this.btnRolAdministrador.UseVisualStyleBackColor = false;
            this.btnRolAdministrador.Click += new System.EventHandler(this.btnRolAdministrador_Click);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblEmail.Location = new System.Drawing.Point(30, 235);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Correo electrónico";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(30, 256);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(280, 25);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblPassword.Location = new System.Drawing.Point(30, 292);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Contraseña";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.Location = new System.Drawing.Point(30, 313);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Size = new System.Drawing.Size(280, 25);
            // 
            // btnIniciarSesion
            // 
            this.btnIniciarSesion.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnIniciarSesion.FlatAppearance.BorderSize = 0;
            this.btnIniciarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciarSesion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIniciarSesion.ForeColor = System.Drawing.Color.White;
            this.btnIniciarSesion.Location = new System.Drawing.Point(30, 358);
            this.btnIniciarSesion.Name = "btnIniciarSesion";
            this.btnIniciarSesion.Size = new System.Drawing.Size(280, 38);
            this.btnIniciarSesion.Text = "Iniciar sesión";
            this.btnIniciarSesion.UseVisualStyleBackColor = false;
            this.btnIniciarSesion.Click += new System.EventHandler(this.btnIniciarSesion_Click);
            // 
            // lblSinCuenta
            // 
            this.lblSinCuenta.AutoSize = true;
            this.lblSinCuenta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSinCuenta.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSinCuenta.Location = new System.Drawing.Point(62, 418);
            this.lblSinCuenta.Name = "lblSinCuenta";
            this.lblSinCuenta.Text = "¿No tienes cuenta?";
            // 
            // btnCrearCuenta
            // 
            this.btnCrearCuenta.BackColor = System.Drawing.Color.White;
            this.btnCrearCuenta.FlatAppearance.BorderSize = 0;
            this.btnCrearCuenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCrearCuenta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCrearCuenta.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnCrearCuenta.Location = new System.Drawing.Point(180, 412);
            this.btnCrearCuenta.Name = "btnCrearCuenta";
            this.btnCrearCuenta.Size = new System.Drawing.Size(100, 26);
            this.btnCrearCuenta.Text = "Crear cuenta";
            this.btnCrearCuenta.UseVisualStyleBackColor = false;
            this.btnCrearCuenta.Click += new System.EventHandler(this.btnCrearCuenta_Click);
            // 
            // FormInicioSesion
            // 
            this.AcceptButton = this.btnIniciarSesion;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(420, 540);
            this.Controls.Add(this.panelTarjeta);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormInicioSesion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Planea - Iniciar sesión";
            this.panelTarjeta.ResumeLayout(false);
            this.panelTarjeta.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
