namespace ProyectoFinal1
{
    partial class LoginEmpleados
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginEmpleados));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtCorreoEmpleado = new System.Windows.Forms.TextBox();
            this.txtContrasenaEmpleado = new System.Windows.Forms.TextBox();
            this.btnSalirEmpleados = new System.Windows.Forms.Button();
            this.btnEntrarEmpleados = new System.Windows.Forms.Button();
            this.chkMostrarClave = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(241, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "CORREO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(241, 143);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "CONTRASEÑA";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(86, 62);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(139, 129);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // txtCorreoEmpleado
            // 
            this.txtCorreoEmpleado.Location = new System.Drawing.Point(392, 86);
            this.txtCorreoEmpleado.Name = "txtCorreoEmpleado";
            this.txtCorreoEmpleado.Size = new System.Drawing.Size(138, 22);
            this.txtCorreoEmpleado.TabIndex = 3;
            // 
            // txtContrasenaEmpleado
            // 
            this.txtContrasenaEmpleado.Location = new System.Drawing.Point(392, 137);
            this.txtContrasenaEmpleado.Name = "txtContrasenaEmpleado";
            this.txtContrasenaEmpleado.Size = new System.Drawing.Size(138, 22);
            this.txtContrasenaEmpleado.TabIndex = 4;
            this.txtContrasenaEmpleado.UseSystemPasswordChar = true;
            // 
            // btnSalirEmpleados
            // 
            this.btnSalirEmpleados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSalirEmpleados.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalirEmpleados.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSalirEmpleados.Location = new System.Drawing.Point(429, 202);
            this.btnSalirEmpleados.Name = "btnSalirEmpleados";
            this.btnSalirEmpleados.Size = new System.Drawing.Size(181, 36);
            this.btnSalirEmpleados.TabIndex = 10;
            this.btnSalirEmpleados.Text = "&SALIR";
            this.btnSalirEmpleados.UseVisualStyleBackColor = false;
            this.btnSalirEmpleados.Click += new System.EventHandler(this.btnSalirEmpleados_Click);
            // 
            // btnEntrarEmpleados
            // 
            this.btnEntrarEmpleados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnEntrarEmpleados.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEntrarEmpleados.FlatAppearance.BorderSize = 0;
            this.btnEntrarEmpleados.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrarEmpleados.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnEntrarEmpleados.Location = new System.Drawing.Point(219, 203);
            this.btnEntrarEmpleados.Name = "btnEntrarEmpleados";
            this.btnEntrarEmpleados.Size = new System.Drawing.Size(181, 34);
            this.btnEntrarEmpleados.TabIndex = 9;
            this.btnEntrarEmpleados.Text = "&ENTRAR";
            this.btnEntrarEmpleados.UseVisualStyleBackColor = false;
            this.btnEntrarEmpleados.Click += new System.EventHandler(this.btnEntrarEmpleados_Click);
            // 
            // chkMostrarClave
            // 
            this.chkMostrarClave.AutoSize = true;
            this.chkMostrarClave.Location = new System.Drawing.Point(392, 165);
            this.chkMostrarClave.Name = "chkMostrarClave";
            this.chkMostrarClave.Size = new System.Drawing.Size(146, 20);
            this.chkMostrarClave.TabIndex = 11;
            this.chkMostrarClave.Text = "Mostrar Contraseña";
            this.chkMostrarClave.UseVisualStyleBackColor = true;
            this.chkMostrarClave.CheckedChanged += new System.EventHandler(this.chkMostrarClave_CheckedChanged);
            // 
            // LoginEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(683, 282);
            this.Controls.Add(this.chkMostrarClave);
            this.Controls.Add(this.btnSalirEmpleados);
            this.Controls.Add(this.btnEntrarEmpleados);
            this.Controls.Add(this.txtContrasenaEmpleado);
            this.Controls.Add(this.txtCorreoEmpleado);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "LoginEmpleados";
            this.Text = "&LoginEmpleados";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtCorreoEmpleado;
        private System.Windows.Forms.TextBox txtContrasenaEmpleado;
        private System.Windows.Forms.Button btnSalirEmpleados;
        private System.Windows.Forms.Button btnEntrarEmpleados;
        private System.Windows.Forms.CheckBox chkMostrarClave;
    }
}