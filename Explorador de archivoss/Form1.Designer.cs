namespace Explorador_de_archivoss
{
    partial class Form1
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
            
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.treeView = new System.Windows.Forms.TreeView();
            this.imageList = new System.Windows.Forms.ImageList(this.components);
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.lvArchivos = new System.Windows.Forms.ListView();
            this.colNombre = new System.Windows.Forms.ColumnHeader();
            this.colTipo = new System.Windows.Forms.ColumnHeader();
            this.colTamaño = new System.Windows.Forms.ColumnHeader();
            this.colFecha = new System.Windows.Forms.ColumnHeader();
            this.colRuta = new System.Windows.Forms.ColumnHeader();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.txtInfo = new System.Windows.Forms.TextBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.pnlControl = new System.Windows.Forms.Panel();
            this.btnAtras = new System.Windows.Forms.Button();
            this.btnCarpeta = new System.Windows.Forms.Button();
            this.cmbVista = new System.Windows.Forms.ComboBox();
            this.lblVista = new System.Windows.Forms.Label();
            this.lblRuta = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            this.pnlControl.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            
            // splitContainer (Árbol | Contenido)
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 80);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Panel1.Controls.Add(this.treeView);
            this.splitContainer.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer.Size = new System.Drawing.Size(1100, 400);
            this.splitContainer.SplitterDistance = 250;
            this.splitContainer.TabIndex = 0;
            
            // treeView
            this.treeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView.ImageIndex = 0;
            this.treeView.ImageList = this.imageList;
            this.treeView.Location = new System.Drawing.Point(0, 0);
            this.treeView.Name = "treeView";
            this.treeView.SelectedImageIndex = 0;
            this.treeView.Size = new System.Drawing.Size(250, 400);
            this.treeView.TabIndex = 0;
            this.treeView.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.TreeView_BeforeExpand);
            this.treeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeView_AfterSelect);
            
            // imageList
            this.imageList.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList.TransparentColor = System.Drawing.Color.Transparent;
            
            // splitContainer2 (ListView | Info)
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer2.Panel1.Controls.Add(this.lvArchivos);
            this.splitContainer2.Panel2.Controls.Add(this.pnlInfo);
            this.splitContainer2.Size = new System.Drawing.Size(846, 400);
            this.splitContainer2.SplitterDistance = 280;
            this.splitContainer2.TabIndex = 0;
            
            // lvArchivos
            this.lvArchivos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colNombre,
            this.colTipo,
            this.colTamaño,
            this.colFecha,
            this.colRuta});
            this.lvArchivos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvArchivos.FullRowSelect = true;
            this.lvArchivos.Location = new System.Drawing.Point(0, 0);
            this.lvArchivos.Name = "lvArchivos";
            this.lvArchivos.Size = new System.Drawing.Size(846, 280);
            this.lvArchivos.SmallImageList = this.imageList;
            this.lvArchivos.TabIndex = 0;
            this.lvArchivos.UseCompatibleStateImageBehavior = false;
            this.lvArchivos.View = System.Windows.Forms.View.Details;
            this.lvArchivos.DoubleClick += new System.EventHandler(this.LvArchivos_DoubleClick);
            this.lvArchivos.SelectedIndexChanged += new System.EventHandler(this.LvArchivos_SelectedIndexChanged);
            
            // colNombre
            this.colNombre.Text = "Nombre";
            this.colNombre.Width = 250;
            
            // colTipo
            this.colTipo.Text = "Tipo";
            this.colTipo.Width = 80;
            
            // colTamaño
            this.colTamaño.Text = "Tamaño";
            this.colTamaño.Width = 80;
            
            // colFecha
            this.colFecha.Text = "Fecha de Creación";
            this.colFecha.Width = 150;
            
            // colRuta
            this.colRuta.Text = "Ruta";
            this.colRuta.Width = 200;
            
            // pnlInfo
            this.pnlInfo.Controls.Add(this.txtInfo);
            this.pnlInfo.Controls.Add(this.lblInfo);
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInfo.Location = new System.Drawing.Point(0, 0);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(846, 116);
            this.pnlInfo.TabIndex = 1;
            
            // lblInfo
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(10, 10);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(111, 13);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Información del Archivo:";
            
            // txtInfo
            this.txtInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInfo.Location = new System.Drawing.Point(0, 23);
            this.txtInfo.Multiline = true;
            this.txtInfo.Name = "txtInfo";
            this.txtInfo.ReadOnly = true;
            this.txtInfo.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtInfo.Size = new System.Drawing.Size(846, 93);
            this.txtInfo.TabIndex = 1;
            
            // pnlControl
            this.pnlControl.Controls.Add(this.lblRuta);
            this.pnlControl.Controls.Add(this.lblVista);
            this.pnlControl.Controls.Add(this.cmbVista);
            this.pnlControl.Controls.Add(this.btnAtras);
            this.pnlControl.Controls.Add(this.btnCarpeta);
            this.pnlControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlControl.Location = new System.Drawing.Point(0, 0);
            this.pnlControl.Name = "pnlControl";
            this.pnlControl.Size = new System.Drawing.Size(1100, 80);
            this.pnlControl.TabIndex = 1;
            
            // btnCarpeta
            this.btnCarpeta.Location = new System.Drawing.Point(12, 12);
            this.btnCarpeta.Name = "btnCarpeta";
            this.btnCarpeta.Size = new System.Drawing.Size(120, 28);
            this.btnCarpeta.TabIndex = 1;
            this.btnCarpeta.Text = "📁 Seleccionar Carpeta";
            this.btnCarpeta.UseVisualStyleBackColor = true;
            this.btnCarpeta.Click += new System.EventHandler(this.BtnCarpeta_Click);
            
            // btnAtras
            this.btnAtras.Location = new System.Drawing.Point(140, 12);
            this.btnAtras.Name = "btnAtras";
            this.btnAtras.Size = new System.Drawing.Size(80, 28);
            this.btnAtras.TabIndex = 2;
            this.btnAtras.Text = "← Atrás";
            this.btnAtras.UseVisualStyleBackColor = true;
            this.btnAtras.Click += new System.EventHandler(this.BtnAtras_Click);
            
            // lblVista
            this.lblVista.AutoSize = true;
            this.lblVista.Location = new System.Drawing.Point(230, 17);
            this.lblVista.Name = "lblVista";
            this.lblVista.Size = new System.Drawing.Size(72, 13);
            this.lblVista.TabIndex = 3;
            this.lblVista.Text = "Vista:";
            
            // cmbVista
            this.cmbVista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVista.FormattingEnabled = true;
            this.cmbVista.Items.AddRange(new object[] {
            "Detalles",
            "Iconos",
            "Lista"});
            this.cmbVista.Location = new System.Drawing.Point(308, 14);
            this.cmbVista.Name = "cmbVista";
            this.cmbVista.Size = new System.Drawing.Size(121, 21);
            this.cmbVista.TabIndex = 4;
            this.cmbVista.SelectedIndex = 0;
            this.cmbVista.SelectedIndexChanged += new System.EventHandler(this.CmbVista_SelectedIndexChanged);
            
            // lblRuta
            this.lblRuta.AutoSize = true;
            this.lblRuta.Location = new System.Drawing.Point(12, 47);
            this.lblRuta.Name = "lblRuta";
            this.lblRuta.Size = new System.Drawing.Size(35, 13);
            this.lblRuta.TabIndex = 5;
            this.lblRuta.Text = "Ruta...";
            
            // statusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 480);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip.TabIndex = 2;
            
            // toolStripStatusLabel
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(118, 17);
            this.toolStripStatusLabel.Text = "Elementos: 0";
            
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 502);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.pnlControl);
            this.Controls.Add(this.statusStrip);
            this.Name = "Form1";
            this.Text = "Explorador de Archivos Avanzado";
            this.Load += new System.EventHandler(this.Form1_Load);
            
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.pnlInfo.ResumeLayout(false);
            this.pnlInfo.PerformLayout();
            this.pnlControl.ResumeLayout(false);
            this.pnlControl.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.TreeView treeView;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ListView lvArchivos;
        private System.Windows.Forms.ColumnHeader colNombre;
        private System.Windows.Forms.ColumnHeader colTipo;
        private System.Windows.Forms.ColumnHeader colTamaño;
        private System.Windows.Forms.ColumnHeader colFecha;
        private System.Windows.Forms.ColumnHeader colRuta;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.TextBox txtInfo;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.ImageList imageList;
        private System.Windows.Forms.Button btnCarpeta;
        private System.Windows.Forms.Button btnAtras;
        private System.Windows.Forms.ComboBox cmbVista;
        private System.Windows.Forms.Label lblVista;
        private System.Windows.Forms.Label lblRuta;
        private System.Windows.Forms.Panel pnlControl;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
    }
}

