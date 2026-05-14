namespace Vista
{
    partial class Editar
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
            this.label1 = new System.Windows.Forms.Label();
            this.cmbETipo = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtEMarca = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.udECantidad = new System.Windows.Forms.NumericUpDown();
            this.txtEProvedor = new System.Windows.Forms.TextBox();
            this.txtENombre = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.udECantidad)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkCyan;
            this.label1.Location = new System.Drawing.Point(109, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "EDITAR";
            // 
            // cmbETipo
            // 
            this.cmbETipo.Cursor = System.Windows.Forms.Cursors.Default;
            this.cmbETipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbETipo.FormattingEnabled = true;
            this.cmbETipo.Items.AddRange(new object[] {
            "Herramienta",
            "Repuesto"});
            this.cmbETipo.Location = new System.Drawing.Point(112, 145);
            this.cmbETipo.Name = "cmbETipo";
            this.cmbETipo.Size = new System.Drawing.Size(100, 21);
            this.cmbETipo.TabIndex = 23;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.DarkCyan;
            this.label6.Location = new System.Drawing.Point(52, 151);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(28, 13);
            this.label6.TabIndex = 22;
            this.label6.Text = "Tipo";
            // 
            // txtEMarca
            // 
            this.txtEMarca.Location = new System.Drawing.Point(112, 89);
            this.txtEMarca.Name = "txtEMarca";
            this.txtEMarca.Size = new System.Drawing.Size(100, 20);
            this.txtEMarca.TabIndex = 21;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.DarkCyan;
            this.label3.Location = new System.Drawing.Point(52, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 20;
            this.label3.Text = "Marca";
            // 
            // btnGuardar
            // 
            this.btnGuardar.ForeColor = System.Drawing.Color.Teal;
            this.btnGuardar.Location = new System.Drawing.Point(112, 209);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 19;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // udECantidad
            // 
            this.udECantidad.Location = new System.Drawing.Point(112, 175);
            this.udECantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udECantidad.Name = "udECantidad";
            this.udECantidad.Size = new System.Drawing.Size(100, 20);
            this.udECantidad.TabIndex = 18;
            this.udECantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtEProvedor
            // 
            this.txtEProvedor.Location = new System.Drawing.Point(112, 117);
            this.txtEProvedor.Name = "txtEProvedor";
            this.txtEProvedor.Size = new System.Drawing.Size(100, 20);
            this.txtEProvedor.TabIndex = 17;
            // 
            // txtENombre
            // 
            this.txtENombre.Location = new System.Drawing.Point(112, 58);
            this.txtENombre.Name = "txtENombre";
            this.txtENombre.Size = new System.Drawing.Size(100, 20);
            this.txtENombre.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.DarkCyan;
            this.label5.Location = new System.Drawing.Point(49, 178);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "Cantidad";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.DarkCyan;
            this.label4.Location = new System.Drawing.Point(49, 122);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Provedor";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.DarkCyan;
            this.label2.Location = new System.Drawing.Point(49, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Nombre";
            // 
            // Editar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(285, 255);
            this.Controls.Add(this.cmbETipo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtEMarca);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.udECantidad);
            this.Controls.Add(this.txtEProvedor);
            this.Controls.Add(this.txtENombre);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Editar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Editar";
            ((System.ComponentModel.ISupportInitialize)(this.udECantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbETipo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtEMarca;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.NumericUpDown udECantidad;
        private System.Windows.Forms.TextBox txtEProvedor;
        private System.Windows.Forms.TextBox txtENombre;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
    }
}