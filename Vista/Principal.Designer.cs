namespace Vista
{
    partial class Principal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnOpciones = new System.Windows.Forms.ToolStripMenuItem();
            this.opRegistrar = new System.Windows.Forms.ToolStripMenuItem();
            this.opListar = new System.Windows.Forms.ToolStripMenuItem();
            this.mnPrueba = new System.Windows.Forms.ToolStripMenuItem();
            this.opConexion = new System.Windows.Forms.ToolStripMenuItem();
            this.moduloInventarioDataSet = new Vista.ModuloInventarioDataSet();
            this.moduloInventarioDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mnAcercaDe = new System.Windows.Forms.ToolStripMenuItem();
            this.opInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.moduloInventarioDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.moduloInventarioDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Gray;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnAcercaDe,
            this.mnOpciones,
            this.mnPrueba});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(686, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnOpciones
            // 
            this.mnOpciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opRegistrar,
            this.opListar});
            this.mnOpciones.Name = "mnOpciones";
            this.mnOpciones.Size = new System.Drawing.Size(69, 20);
            this.mnOpciones.Text = "Opciones";
            // 
            // opRegistrar
            // 
            this.opRegistrar.Name = "opRegistrar";
            this.opRegistrar.Size = new System.Drawing.Size(180, 22);
            this.opRegistrar.Text = "Registrar";
            this.opRegistrar.Click += new System.EventHandler(this.opRegistrar_Click);
            // 
            // opListar
            // 
            this.opListar.Name = "opListar";
            this.opListar.Size = new System.Drawing.Size(180, 22);
            this.opListar.Text = "Listar";
            this.opListar.Click += new System.EventHandler(this.opListar_Click);
            // 
            // mnPrueba
            // 
            this.mnPrueba.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opConexion});
            this.mnPrueba.Name = "mnPrueba";
            this.mnPrueba.Size = new System.Drawing.Size(56, 20);
            this.mnPrueba.Text = "Prueba";
            // 
            // opConexion
            // 
            this.opConexion.Name = "opConexion";
            this.opConexion.Size = new System.Drawing.Size(180, 22);
            this.opConexion.Text = "Conexion";
            this.opConexion.Click += new System.EventHandler(this.opConexion_Click);
            // 
            // moduloInventarioDataSet
            // 
            this.moduloInventarioDataSet.DataSetName = "ModuloInventarioDataSet";
            this.moduloInventarioDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // moduloInventarioDataSetBindingSource
            // 
            this.moduloInventarioDataSetBindingSource.DataSource = this.moduloInventarioDataSet;
            this.moduloInventarioDataSetBindingSource.Position = 0;
            // 
            // mnAcercaDe
            // 
            this.mnAcercaDe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opInfo});
            this.mnAcercaDe.Name = "mnAcercaDe";
            this.mnAcercaDe.Size = new System.Drawing.Size(71, 20);
            this.mnAcercaDe.Text = "Acerca de";
            // 
            // opInfo
            // 
            this.opInfo.Name = "opInfo";
            this.opInfo.Size = new System.Drawing.Size(180, 22);
            this.opInfo.Text = "Informacion";
            this.opInfo.Click += new System.EventHandler(this.opInfo_Click);
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Vista.Properties.Resources._360_F_431198909_DwGgs82ot1BTZ7wu6dnvwpBRTKVDZROd;
            this.ClientSize = new System.Drawing.Size(686, 334);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Principal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Principal";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.moduloInventarioDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.moduloInventarioDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnOpciones;
        private System.Windows.Forms.ToolStripMenuItem opRegistrar;
        private System.Windows.Forms.ToolStripMenuItem opListar;
        private System.Windows.Forms.ToolStripMenuItem mnPrueba;
        private System.Windows.Forms.ToolStripMenuItem opConexion;
        private System.Windows.Forms.BindingSource moduloInventarioDataSetBindingSource;
        private ModuloInventarioDataSet moduloInventarioDataSet;
        private System.Windows.Forms.ToolStripMenuItem mnAcercaDe;
        private System.Windows.Forms.ToolStripMenuItem opInfo;
    }
}

