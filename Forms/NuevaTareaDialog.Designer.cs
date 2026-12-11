namespace ProyectoDeskstop.Forms
{
    partial class NuevaTareaDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.lblProyecto = new System.Windows.Forms.Label();
            this.cmbProyecto = new System.Windows.Forms.ComboBox();
            this.lblPrioridad = new System.Windows.Forms.Label();
            this.cmbPrioridad = new System.Windows.Forms.ComboBox();
            this.lblResponsable = new System.Windows.Forms.Label();
            this.cmbResponsable = new System.Windows.Forms.ComboBox();
            this.lblLimite = new System.Windows.Forms.Label();
            this.dtpLimite = new System.Windows.Forms.DateTimePicker();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.Location = new System.Drawing.Point(15, 15);
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Text = "Título de la tarea:";
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(15, 35);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(330, 24);
            this.txtTitulo.TabIndex = 1;
            // 
            // lblProyecto
            // 
            this.lblProyecto.Location = new System.Drawing.Point(15, 71);
            this.lblProyecto.AutoSize = true;
            this.lblProyecto.Text = "Proyecto";
            this.lblProyecto.Name = "lblProyecto";
            this.lblProyecto.TabIndex = 2;
            // 
            // cmbProyecto
            // 
            this.cmbProyecto.Location = new System.Drawing.Point(15, 91);
            this.cmbProyecto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProyecto.FormattingEnabled = true;
            this.cmbProyecto.Name = "cmbProyecto";
            this.cmbProyecto.Size = new System.Drawing.Size(330, 24);
            this.cmbProyecto.TabIndex = 3;
            // 
            // lblPrioridad
            // 
            this.lblPrioridad.Location = new System.Drawing.Point(15, 127);
            this.lblPrioridad.AutoSize = true;
            this.lblPrioridad.Text = "Prioridad";
            this.lblPrioridad.Name = "lblPrioridad";
            this.lblPrioridad.TabIndex = 4;
            // 
            // cmbPrioridad
            // 
            this.cmbPrioridad.Location = new System.Drawing.Point(15, 147);
            this.cmbPrioridad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrioridad.FormattingEnabled = true;
            this.cmbPrioridad.Name = "cmbPrioridad";
            this.cmbPrioridad.Size = new System.Drawing.Size(330, 24);
            this.cmbPrioridad.TabIndex = 5;
            // 
            // lblResponsable
            // 
            this.lblResponsable.Location = new System.Drawing.Point(15, 183);
            this.lblResponsable.AutoSize = true;
            this.lblResponsable.Text = "Responsable";
            this.lblResponsable.Name = "lblResponsable";
            this.lblResponsable.TabIndex = 6;
            // 
            // cmbResponsable
            // 
            this.cmbResponsable.Location = new System.Drawing.Point(15, 203);
            this.cmbResponsable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResponsable.FormattingEnabled = true;
            this.cmbResponsable.Name = "cmbResponsable";
            this.cmbResponsable.Size = new System.Drawing.Size(330, 24);
            this.cmbResponsable.TabIndex = 7;
            // 
            // lblLimite
            // 
            this.lblLimite.Location = new System.Drawing.Point(15, 239);
            this.lblLimite.AutoSize = true;
            this.lblLimite.Text = "Fecha límite";
            this.lblLimite.Name = "lblLimite";
            this.lblLimite.TabIndex = 8;
            // 
            // dtpLimite
            // 
            this.dtpLimite.Location = new System.Drawing.Point(15, 259);
            this.dtpLimite.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLimite.Name = "dtpLimite";
            this.dtpLimite.Size = new System.Drawing.Size(330, 24);
            this.dtpLimite.TabIndex = 9;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(150, 300);
            this.btnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAceptar.Text = "Crear tarea";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(95, 30);
            this.btnAceptar.TabIndex = 10;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(255, 300);
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(95, 30);
            this.btnCancelar.TabIndex = 11;
            // 
            // NuevaTareaDialog
            // 
            this.AcceptButton = this.btnAceptar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(360, 345);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.lblProyecto);
            this.Controls.Add(this.cmbProyecto);
            this.Controls.Add(this.lblPrioridad);
            this.Controls.Add(this.cmbPrioridad);
            this.Controls.Add(this.lblResponsable);
            this.Controls.Add(this.cmbResponsable);
            this.Controls.Add(this.lblLimite);
            this.Controls.Add(this.dtpLimite);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnCancelar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NuevaTareaDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Crear tarea";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblProyecto;
        private System.Windows.Forms.ComboBox cmbProyecto;
        private System.Windows.Forms.Label lblPrioridad;
        private System.Windows.Forms.ComboBox cmbPrioridad;
        private System.Windows.Forms.Label lblResponsable;
        private System.Windows.Forms.ComboBox cmbResponsable;
        private System.Windows.Forms.Label lblLimite;
        private System.Windows.Forms.DateTimePicker dtpLimite;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
