namespace Pry.Lopez.SP3
{
    partial class frmRespuestoAutos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMarcaDeRespuesto = new Label();
            lblOrigen = new Label();
            lblNumero = new Label();
            lblDescripcion = new Label();
            lblPrecio = new Label();
            cmbMarca = new ComboBox();
            txtPrecio = new TextBox();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            lblIngresaElRespuesto = new Label();
            txtDescripcion = new TextBox();
            lblConsultaDeRespuesto = new Label();
            lblMarca = new Label();
            cmbMarcaConsulta = new ComboBox();
            lblOrigen2 = new Label();
            NupNúmero = new NumericUpDown();
            cmbOrigen = new ComboBox();
            btnBuscar = new Button();
            lstConsulta = new ListBox();
            rdbNacionalConsulta = new RadioButton();
            rdbInternacionalConsulta = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)NupNúmero).BeginInit();
            SuspendLayout();
            // 
            // lblMarcaDeRespuesto
            // 
            lblMarcaDeRespuesto.AutoSize = true;
            lblMarcaDeRespuesto.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMarcaDeRespuesto.Location = new Point(73, 59);
            lblMarcaDeRespuesto.Name = "lblMarcaDeRespuesto";
            lblMarcaDeRespuesto.Size = new Size(121, 15);
            lblMarcaDeRespuesto.TabIndex = 3;
            lblMarcaDeRespuesto.Text = "Marca De Respuesto";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrigen.Location = new Point(137, 131);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(45, 15);
            lblOrigen.TabIndex = 4;
            lblOrigen.Text = "Origen";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNumero.Location = new Point(266, 59);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(53, 15);
            lblNumero.TabIndex = 5;
            lblNumero.Text = "Número";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescripcion.Location = new Point(73, 208);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 6;
            lblDescripcion.Text = "Descripcion";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrecio.Location = new Point(489, 59);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(42, 15);
            lblPrecio.TabIndex = 7;
            lblPrecio.Text = "Precio";
            // 
            // cmbMarca
            // 
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Items.AddRange(new object[] { "­", "P", "F", "R" });
            cmbMarca.Location = new Point(73, 77);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(121, 23);
            cmbMarca.TabIndex = 8;
            cmbMarca.SelectedIndexChanged += cmbxMarca_SelectedIndexChanged;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(482, 77);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(121, 23);
            txtPrecio.TabIndex = 11;
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.ForestGreen;
            btnAgregar.Location = new Point(171, 257);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(109, 27);
            btnAgregar.TabIndex = 12;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.Red;
            btnLimpiar.Location = new Point(337, 257);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(114, 27);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblIngresaElRespuesto
            // 
            lblIngresaElRespuesto.AutoSize = true;
            lblIngresaElRespuesto.Font = new Font("Cambria", 20.25F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblIngresaElRespuesto.ForeColor = Color.MidnightBlue;
            lblIngresaElRespuesto.Location = new Point(187, 9);
            lblIngresaElRespuesto.Name = "lblIngresaElRespuesto";
            lblIngresaElRespuesto.Size = new Size(264, 32);
            lblIngresaElRespuesto.TabIndex = 17;
            lblIngresaElRespuesto.Text = "Ingresa El Respuesto";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(171, 178);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(280, 73);
            txtDescripcion.TabIndex = 18;
            // 
            // lblConsultaDeRespuesto
            // 
            lblConsultaDeRespuesto.AutoSize = true;
            lblConsultaDeRespuesto.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblConsultaDeRespuesto.ForeColor = Color.MidnightBlue;
            lblConsultaDeRespuesto.Location = new Point(171, 297);
            lblConsultaDeRespuesto.Name = "lblConsultaDeRespuesto";
            lblConsultaDeRespuesto.Size = new Size(293, 37);
            lblConsultaDeRespuesto.TabIndex = 19;
            lblConsultaDeRespuesto.Text = "Consulta De Respuesto";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMarca.Location = new Point(23, 458);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(41, 15);
            lblMarca.TabIndex = 20;
            lblMarca.Text = "Marca";
            // 
            // cmbMarcaConsulta
            // 
            cmbMarcaConsulta.FormattingEnabled = true;
            cmbMarcaConsulta.Items.AddRange(new object[] { "P", "F", "R" });
            cmbMarcaConsulta.Location = new Point(94, 455);
            cmbMarcaConsulta.Name = "cmbMarcaConsulta";
            cmbMarcaConsulta.Size = new Size(121, 23);
            cmbMarcaConsulta.TabIndex = 21;
            // 
            // lblOrigen2
            // 
            lblOrigen2.AutoSize = true;
            lblOrigen2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrigen2.Location = new Point(309, 458);
            lblOrigen2.Name = "lblOrigen2";
            lblOrigen2.Size = new Size(45, 15);
            lblOrigen2.TabIndex = 22;
            lblOrigen2.Text = "Origen";
            // 
            // NupNúmero
            // 
            NupNúmero.Location = new Point(266, 78);
            NupNúmero.Name = "NupNúmero";
            NupNúmero.Size = new Size(120, 23);
            NupNúmero.TabIndex = 25;
            // 
            // cmbOrigen
            // 
            cmbOrigen.FormattingEnabled = true;
            cmbOrigen.Items.AddRange(new object[] { "N", "I" });
            cmbOrigen.Location = new Point(214, 128);
            cmbOrigen.Name = "cmbOrigen";
            cmbOrigen.Size = new Size(172, 23);
            cmbOrigen.TabIndex = 26;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(561, 455);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(74, 26);
            btnBuscar.TabIndex = 28;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lstConsulta
            // 
            lstConsulta.FormattingEnabled = true;
            lstConsulta.ItemHeight = 15;
            lstConsulta.Location = new Point(171, 337);
            lstConsulta.Name = "lstConsulta";
            lstConsulta.Size = new Size(280, 94);
            lstConsulta.TabIndex = 29;
            // 
            // rdbNacionalConsulta
            // 
            rdbNacionalConsulta.AutoSize = true;
            rdbNacionalConsulta.Location = new Point(370, 447);
            rdbNacionalConsulta.Name = "rdbNacionalConsulta";
            rdbNacionalConsulta.Size = new Size(72, 19);
            rdbNacionalConsulta.TabIndex = 30;
            rdbNacionalConsulta.TabStop = true;
            rdbNacionalConsulta.Text = "Nacional";
            rdbNacionalConsulta.UseVisualStyleBackColor = true;
            // 
            // rdbInternacionalConsulta
            // 
            rdbInternacionalConsulta.AutoSize = true;
            rdbInternacionalConsulta.Location = new Point(370, 472);
            rdbInternacionalConsulta.Name = "rdbInternacionalConsulta";
            rdbInternacionalConsulta.Size = new Size(94, 19);
            rdbInternacionalConsulta.TabIndex = 31;
            rdbInternacionalConsulta.TabStop = true;
            rdbInternacionalConsulta.Text = "Internacional";
            rdbInternacionalConsulta.UseVisualStyleBackColor = true;
            // 
            // frmRespuestoAutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(677, 515);
            Controls.Add(rdbInternacionalConsulta);
            Controls.Add(rdbNacionalConsulta);
            Controls.Add(lstConsulta);
            Controls.Add(btnBuscar);
            Controls.Add(cmbOrigen);
            Controls.Add(NupNúmero);
            Controls.Add(lblOrigen2);
            Controls.Add(cmbMarcaConsulta);
            Controls.Add(lblMarca);
            Controls.Add(lblConsultaDeRespuesto);
            Controls.Add(txtDescripcion);
            Controls.Add(lblIngresaElRespuesto);
            Controls.Add(btnLimpiar);
            Controls.Add(btnAgregar);
            Controls.Add(txtPrecio);
            Controls.Add(cmbMarca);
            Controls.Add(lblPrecio);
            Controls.Add(lblDescripcion);
            Controls.Add(lblNumero);
            Controls.Add(lblOrigen);
            Controls.Add(lblMarcaDeRespuesto);
            Name = "frmRespuestoAutos";
            Text = "Venta de Respuesto";
            Load += frm_Load;
            ((System.ComponentModel.ISupportInitialize)NupNúmero).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblMarcaDeRespuesto;
        private Label lblOrigen;
        private Label lblNumero;
        private Label lblDescripcion;
        private Label lblPrecio;
        private ComboBox cmbMarca;
        private TextBox txtPrecio;
        private Button btnAgregar;
        private Button btnLimpiar;
        private Label lblIngresaElRespuesto;
        private TextBox txtDescripcion;
        private Label lblConsultaDeRespuesto;
        private Label lblMarca;
        private ComboBox cmbMarcaConsulta;
        private Label lblOrigen2;
        private NumericUpDown NupNúmero;
        private ComboBox cmbOrigen;
        private Button btnBuscar;
        private ListBox lstConsulta;
        private RadioButton rdbNacionalConsulta;
        private RadioButton rdbInternacionalConsulta;
    }
}
