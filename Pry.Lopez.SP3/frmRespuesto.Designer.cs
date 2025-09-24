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
            cmbxMarca = new ComboBox();
            txtPrecio = new TextBox();
            btnAgregar = new Button();
            mskNúmero = new MaskedTextBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            btnLimpiar = new Button();
            lblIngresaElRespuesto = new Label();
            textBox1 = new TextBox();
            lblConsultaDeRespuesto = new Label();
            lblMarca = new Label();
            comboBox1 = new ComboBox();
            lblOrigen2 = new Label();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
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
            // cmbxMarca
            // 
            cmbxMarca.FormattingEnabled = true;
            cmbxMarca.Items.AddRange(new object[] { "(P)Peugot", "(F)Fiat", "(R)Renault" });
            cmbxMarca.Location = new Point(73, 77);
            cmbxMarca.Name = "cmbxMarca";
            cmbxMarca.Size = new Size(121, 23);
            cmbxMarca.TabIndex = 8;
//            cmbxMarca.SelectedIndexChanged += this.comboBox2_SelectedIndexChanged;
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
            //btnAgregar.Click += this.btnAgregar_Click;
            // 
            // mskNúmero
            // 
            mskNúmero.Location = new Point(266, 77);
            mskNúmero.Mask = "000-000";
            mskNúmero.Name = "mskNúmero";
            mskNúmero.Size = new Size(121, 23);
            mskNúmero.TabIndex = 13;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(379, 131);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(72, 19);
            radioButton1.TabIndex = 14;
            radioButton1.TabStop = true;
            radioButton1.Text = "Nacional";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(225, 131);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(94, 19);
            radioButton2.TabIndex = 15;
            radioButton2.TabStop = true;
            radioButton2.Text = "Internacional";
            radioButton2.UseVisualStyleBackColor = true;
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
            // 
            // lblIngresaElRespuesto
            // 
            lblIngresaElRespuesto.AutoSize = true;
            lblIngresaElRespuesto.Font = new Font("Cambria", 20.25F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblIngresaElRespuesto.ForeColor = SystemColors.GrayText;
            lblIngresaElRespuesto.Location = new Point(187, 9);
            lblIngresaElRespuesto.Name = "lblIngresaElRespuesto";
            lblIngresaElRespuesto.Size = new Size(264, 32);
            lblIngresaElRespuesto.TabIndex = 17;
            lblIngresaElRespuesto.Text = "Ingresa El Respuesto";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(171, 178);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(280, 73);
            textBox1.TabIndex = 18;
            // 
            // lblConsultaDeRespuesto
            // 
            lblConsultaDeRespuesto.AutoSize = true;
            lblConsultaDeRespuesto.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblConsultaDeRespuesto.ForeColor = SystemColors.ControlDarkDark;
            lblConsultaDeRespuesto.Location = new Point(171, 301);
            lblConsultaDeRespuesto.Name = "lblConsultaDeRespuesto";
            lblConsultaDeRespuesto.Size = new Size(293, 37);
            lblConsultaDeRespuesto.TabIndex = 19;
            lblConsultaDeRespuesto.Text = "Consulta De Respuesto";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMarca.Location = new Point(73, 364);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(41, 15);
            lblMarca.TabIndex = 20;
            lblMarca.Text = "Marca";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "(P)Peugot", "(F)Fiat", "(R)Renault" });
            comboBox1.Location = new Point(73, 382);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 21;
            // 
            // lblOrigen2
            // 
            lblOrigen2.AutoSize = true;
            lblOrigen2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrigen2.Location = new Point(266, 385);
            lblOrigen2.Name = "lblOrigen2";
            lblOrigen2.Size = new Size(45, 15);
            lblOrigen2.TabIndex = 22;
            lblOrigen2.Text = "Origen";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(337, 364);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(72, 19);
            radioButton3.TabIndex = 23;
            radioButton3.TabStop = true;
            radioButton3.Text = "Nacional";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(337, 406);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(94, 19);
            radioButton4.TabIndex = 24;
            radioButton4.TabStop = true;
            radioButton4.Text = "Internacional";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // frmRespuestoAutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(677, 515);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(lblOrigen2);
            Controls.Add(comboBox1);
            Controls.Add(lblMarca);
            Controls.Add(lblConsultaDeRespuesto);
            Controls.Add(textBox1);
            Controls.Add(lblIngresaElRespuesto);
            Controls.Add(btnLimpiar);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(mskNúmero);
            Controls.Add(btnAgregar);
            Controls.Add(txtPrecio);
            Controls.Add(cmbxMarca);
            Controls.Add(lblPrecio);
            Controls.Add(lblDescripcion);
            Controls.Add(lblNumero);
            Controls.Add(lblOrigen);
            Controls.Add(lblMarcaDeRespuesto);
            Name = "frmRespuestoAutos";
            Text = "Venta de Respuesto";
            Load += frm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblMarcaDeRespuesto;
        private Label lblOrigen;
        private Label lblNumero;
        private Label lblDescripcion;
        private Label lblPrecio;
        private ComboBox cmbxMarca;
        private TextBox txtPrecio;
        private Button btnAgregar;
        private MaskedTextBox mskNúmero;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Button btnLimpiar;
        private Label lblIngresaElRespuesto;
        private TextBox textBox1;
        private Label lblConsultaDeRespuesto;
        private Label lblMarca;
        private ComboBox comboBox1;
        private Label lblOrigen2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
    }
}
